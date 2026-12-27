"""Exercise independently committed effects using SQLite. No external services."""
from concurrent.futures import ThreadPoolExecutor
from contextlib import closing
from pathlib import Path
import sqlite3
import tempfile
from threading import Barrier
import unittest


class InterruptedWrite(Exception):
    pass


def apply(database, key, fail=False):
    with closing(sqlite3.connect(database)) as db, db:
        # Insert first. A duplicate loses the race before the effect can run.
        inserted = db.execute(
            "INSERT INTO receipts VALUES (?, ?, ?) ON CONFLICT DO NOTHING", key
        ).rowcount
        if not inserted:
            return False
        db.execute("INSERT INTO ledger VALUES (?, ?, ?)", key)
        if fail:
            raise InterruptedWrite
        return True


class EffectTests(unittest.TestCase):
    def setUp(self):
        folder = tempfile.TemporaryDirectory()
        self.addCleanup(folder.cleanup)
        self.path = Path(folder.name) / "journal.db"
        with closing(sqlite3.connect(self.path)) as db:
            db.executescript("""
                CREATE TABLE ledger (tenant TEXT, operation TEXT, destination TEXT);
                CREATE TABLE receipts (
                    tenant TEXT NOT NULL, operation TEXT NOT NULL, destination TEXT NOT NULL,
                    PRIMARY KEY (tenant, operation, destination)
                );
            """)

    def effects(self):
        with closing(sqlite3.connect(self.path)) as db:
            return db.execute("SELECT * FROM ledger ORDER BY rowid").fetchall()

    def test_retry_after_second_destination_fails(self):
        first = ("north", "order-7", "inventory")
        second = ("north", "order-7", "billing")
        apply(self.path, first)
        with self.assertRaises(InterruptedWrite):
            apply(self.path, second, fail=True)
        self.assertEqual(self.effects(), [first])

        # New connections simulate reprocessing the same operation on restart.
        for key in [first, second]:
            apply(self.path, key)
        self.assertEqual(self.effects(), [first, second])

    def test_two_workers_observe_the_same_pending_entry(self):
        ready = Barrier(2, timeout=10)
        key = ("north", "order-7", "inventory")

        def worker():
            self.assertEqual(self.effects(), [])
            ready.wait()
            return apply(self.path, key)

        with ThreadPoolExecutor(2) as pool:
            jobs = [pool.submit(worker) for _ in range(2)]
            self.assertCountEqual([job.result() for job in jobs], [True, False])

        other = ("south", "order-7", "inventory")
        apply(self.path, other)
        self.assertEqual(self.effects(), [key, other])


if __name__ == "__main__":
    unittest.main()
