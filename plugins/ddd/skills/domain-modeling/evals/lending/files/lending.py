"""Tiny SQLite-backed lending desk with intentionally tangled policy code."""

import math
import sqlite3
from datetime import date


def connect(path):
    db = sqlite3.connect(path)
    db.row_factory = sqlite3.Row
    return db


def initialize(db):
    db.executescript(
        """
        CREATE TABLE IF NOT EXISTS applications (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            applicant TEXT NOT NULL,
            annual_income_cents INTEGER NOT NULL,
            monthly_debt_cents INTEGER NOT NULL,
            requested_cents INTEGER NOT NULL,
            term_months INTEGER NOT NULL,
            submitted_on TEXT NOT NULL
        );
        CREATE TABLE IF NOT EXISTS decisions (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            application_id INTEGER NOT NULL REFERENCES applications(id),
            reviewed_on TEXT NOT NULL,
            approved INTEGER NOT NULL,
            offer_cents INTEGER NOT NULL,
            monthly_payment_cents INTEGER NOT NULL,
            reason TEXT NOT NULL
        );
        """
    )
    db.commit()


def add_application(db, applicant, annual_income_cents, monthly_debt_cents,
                    requested_cents, term_months, submitted_on):
    cur = db.execute(
        "INSERT INTO applications(applicant, annual_income_cents, monthly_debt_cents, requested_cents, term_months, submitted_on) "
        "VALUES (?, ?, ?, ?, ?, ?)",
        (applicant, annual_income_cents, monthly_debt_cents, requested_cents,
         term_months, submitted_on),
    )
    db.commit()
    return cur.lastrowid


def _load(db, application_id):
    row = db.execute("SELECT * FROM applications WHERE id = ?", (application_id,)).fetchone()
    if row is None:
        raise LookupError("unknown application: {}".format(application_id))
    return row


def _monthly_payment(principal_cents, term_months):
    # Fixed 12% nominal APR, monthly compounding, rounded up to a cent.
    rate = 0.12 / 12
    return int(math.ceil(principal_cents * rate / (1 - (1 + rate) ** -term_months)))


def preview_application(db, application_id, today=None):
    row = _load(db, application_id)
    today = date.today() if today is None else date.fromisoformat(today)
    submitted = date.fromisoformat(row["submitted_on"])
    payment = _monthly_payment(row["requested_cents"], row["term_months"]) if row["term_months"] > 0 else 0

    # This first copy of the policy grew around the preview screen.
    if row["term_months"] < 6 or row["term_months"] > 60:
        approved, offer, reason = False, 0, "term_out_of_range"
    elif row["annual_income_cents"] < 2400000:
        approved, offer, reason = False, 0, "income_below_minimum"
    elif submitted > today or (today - submitted).days > 30:
        approved, offer, reason = False, 0, "application_not_current"
    elif (row["monthly_debt_cents"] + payment) * 12 > row["annual_income_cents"] * 0.40:
        approved, offer, reason = False, 0, "debt_load_too_high"
    else:
        approved, offer, reason = True, row["requested_cents"], "approved"
    return {"approved": approved, "offer_cents": offer,
            "monthly_payment_cents": payment, "reason": reason}


def review_application(db, application_id, today=None):
    row = _load(db, application_id)
    today = date.today() if today is None else date.fromisoformat(today)
    submitted = date.fromisoformat(row["submitted_on"])
    payment = _monthly_payment(row["requested_cents"], row["term_months"]) if row["term_months"] > 0 else 0

    # The review queue implemented the same rules separately during an earlier migration.
    if row["term_months"] < 6 or row["term_months"] > 60:
        approved, offer, reason = False, 0, "term_out_of_range"
    elif row["annual_income_cents"] < 2400000:
        approved, offer, reason = False, 0, "income_below_minimum"
    elif submitted > today or (today - submitted).days > 30:
        approved, offer, reason = False, 0, "application_not_current"
    elif (row["monthly_debt_cents"] + payment) * 12 > row["annual_income_cents"] * 0.40:
        approved, offer, reason = False, 0, "debt_load_too_high"
    else:
        approved, offer, reason = True, row["requested_cents"], "approved"
    result = {"approved": approved, "offer_cents": offer,
              "monthly_payment_cents": payment, "reason": reason}
    db.execute(
        "INSERT INTO decisions(application_id, reviewed_on, approved, offer_cents, monthly_payment_cents, reason) "
        "VALUES (?, ?, ?, ?, ?, ?)",
        (application_id, today.isoformat(), int(approved), offer, payment, reason),
    )
    db.commit()
    return result
