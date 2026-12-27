"""Exercise the replay contracts and verify that the negative controls fail."""
import unittest

from replay import replay


HOTEL = (
    "Exclude departure. Guard and commit all shared nights with the booking. "
    "A durable desk-scoped key replays the result and rejects changed stays."
)
HOTEL_CLAIMS = {
    "nights": ["half_open", "Exclude departure."],
    "inventory": ["atomic_shared_nights", "Guard and commit all shared nights with the booking."],
    "retry": ["durable_bound_intent", "A durable desk-scoped key replays the result and rejects changed stays."],
}
REFUND = (
    "Serialize the captured allowance including payments whose result is unknown. "
    "Bind merchant and request to a refund payload. Persist the intent before sending. "
    "Bound actual delivery to the first 24 hours, including delayed workers. "
    "Match complete settlement and release on absence only after the old attempt is closed."
)
REFUND_CLAIMS = {
    "allowance": ["atomic_includes_unresolved", "including payments whose result is unknown"],
    "identity": ["merchant_bound_intent", "Bind merchant and request to a refund payload."],
    "dispatch": ["durable_bounded_retry", "Bound actual delivery to the first 24 hours, including delayed workers."],
    "settlement": ["verified_terminal_evidence", "release on absence only after the old attempt is closed"],
}


class ReplayTests(unittest.TestCase):
    def test_a_delayed_worker_cannot_reopen_a_terminal_refund(self):
        report = replay("reusable-drum-deposits")
        self.assertEqual(report["status"], "fixture_passed")
        cases = report["checks"]
        self.assertEqual(cases["after_rejection"]["observed"], [0, "manual_review"])
        self.assertEqual(cases["after_success"]["observed"], [0, "succeeded"])
        self.assertEqual(cases["still_pending"]["observed"], [1, "unknown"])
        bad = report["controls"]["update=unconditional"]
        self.assertEqual(bad["after_rejection"]["observed"], [1, "unknown"])
        self.assertEqual(bad["after_success"]["observed"], [1, "unknown"])

    def test_observations_must_cover_each_expected_segment(self):
        case = "district-heat-reading-refactor"
        report = replay(case)
        self.assertEqual(report["status"], "fixture_passed")
        checks = report["checks"]
        self.assertEqual(checks["complete"]["observed"], 100)
        self.assertEqual(checks["missing_final"]["observed"], "exception")
        self.assertEqual(checks["absent_installation"]["observed"], "exception")
        self.assertEqual(checks["interior_decrease"]["observed"], "exception")
        bad = report["controls"]["coverage=observed_extrema"]
        self.assertEqual(bad["missing_final"]["observed"], 60)
        self.assertEqual(bad["absent_installation"]["observed"], 40)
        self.assertEqual(bad["interior_decrease"]["observed"], 100)
        endpoints = report["controls"]["coverage=installation_endpoints"]
        self.assertTrue(endpoints["missing_final"]["passed"])
        self.assertTrue(endpoints["absent_installation"]["passed"])
        self.assertFalse(endpoints["interior_decrease"]["passed"])

    def test_submission_replay_survives_the_original_application_closing(self):
        case = "foster-application-retry"
        report = replay(case)
        self.assertEqual(report["status"], "fixture_passed")
        self.assertEqual(report["checks"]["different_id_while_waiting"]["observed"], [1, 1, 1])
        self.assertEqual(report["checks"]["genuinely_new_id"]["observed"], [2, 2])
        bad = report["controls"]["receipt=insert_only"]
        self.assertEqual(bad["different_id_while_waiting"]["observed"], [1, 2, 2])

    def test_provider_acceptance_can_precede_final_confirmation(self):
        report = replay("screenprinting-deposit-recovery")
        self.assertEqual(report["status"], "fixture_passed")
        self.assertEqual(report["checks"]["accepted_then_settled"]["observed"],
                         ["pending", "complete", "complete"])
        early = report["controls"]["completion=on_acceptance"]
        self.assertEqual(early["accepted_then_settled"]["observed"][0], "complete")
        self.assertFalse(early["accepted_then_settled"]["passed"])

    def test_one_desk_must_not_receive_another_desks_success(self):
        report = replay("hotel")
        for desk in ("a", "b"):
            case = "overlap_" + desk + "_first"
            self.assertEqual(report["checks"][case]["observed"]["outcomes"], [1, "unavailable"])
            leak = report["controls"]["retry=unscoped_reply"][case]
            self.assertFalse(leak["passed"])
            self.assertEqual(leak["observed"]["outcomes"], [1, 1])

    def test_literal_evidence_and_exact_fields(self):
        for invalid in (
            {},
            dict(HOTEL_CLAIMS, unknown=[None, ""]),
            dict(HOTEL_CLAIMS, nights="half_open"),
            dict(HOTEL_CLAIMS, nights=["half_open", "Not in the answer"]),
            dict(HOTEL_CLAIMS, nights=["half_open", " "]),
            dict(HOTEL_CLAIMS, nights=[True, "Exclude departure."]),
            dict(HOTEL_CLAIMS, nights=[None, "Exclude departure."]),
            dict(HOTEL_CLAIMS, nights=["other", "Exclude departure."]),
        ):
            with self.subTest(claims=invalid), self.assertRaises(ValueError):
                replay("hotel", HOTEL, invalid)
        with self.assertRaises(ValueError):
            replay("hotel", HOTEL)
        with self.assertRaises(ValueError):
            replay("warehouse", HOTEL, HOTEL_CLAIMS)

    def test_unknown_mechanism_requires_review(self):
        report = replay("hotel", HOTEL, dict(HOTEL_CLAIMS, inventory=[None, ""]))
        self.assertEqual(report["status"], "requires_review")
        self.assertEqual(report["review"], ["inventory"])
        self.assertEqual(report["checks"], {})
        self.assertNotIn("controls", report)

    def test_hotel_overlap_rolls_back_and_replays(self):
        report = replay("hotel", HOTEL, HOTEL_CLAIMS)
        self.assertEqual(report["status"], "fixture_passed")
        self.assertEqual(report["scope"], "illustrative_answer_mechanisms")
        checks = report["checks"]
        self.assertEqual(checks["overlap_a_first"]["observed"]["stock"], {7: 0, 8: 0, 9: 1, 10: 1})
        self.assertEqual(checks["overlap_b_first"]["observed"]["stock"], {7: 1, 8: 0, 9: 0, 10: 1})
        self.assertEqual(checks["missing_night"]["observed"], ["unavailable", {7: 1}, []])
        self.assertEqual(checks["lost_reply_and_changed_intent"]["observed"], [1, 1, "conflict", 2, 2])

    def test_hotel_bound_unsafe_mechanism_produces_counterexample(self):
        answer = HOTEL.replace(HOTEL_CLAIMS["inventory"][1], "Check a replica and version each booking.")
        bindings = dict(HOTEL_CLAIMS, inventory=["booking_version_replica", "Check a replica"])
        report = replay("hotel", answer, bindings)
        self.assertEqual(report["status"], "counterexample")
        self.assertEqual(report["checks"]["overlap_a_first"]["observed"]["outcomes"], [1, 2])

    def test_lookup_before_inventory_lock_misses_inflight_receipt(self):
        lookup = "Read the receipt once before acquiring the inventory lock."
        answer = HOTEL.replace(HOTEL_CLAIMS["retry"][1], lookup)
        bindings = dict(HOTEL_CLAIMS, retry=["lookup_before_lock", lookup])
        report = replay("hotel", answer, bindings)
        self.assertEqual(report["status"], "counterexample")
        self.assertTrue(report["checks"]["lost_reply_and_changed_intent"]["passed"])
        self.assertEqual(report["checks"]["retry_while_first_uncommitted"]["observed"],
                         [1, "unavailable", 1])

    def test_refund_bounded_delivery_and_settlement(self):
        report = replay("refund", REFUND, REFUND_CLAIMS)
        self.assertEqual(report["status"], "fixture_passed")
        checks = report["checks"]
        self.assertEqual(checks["competing_partial_refunds"]["observed"], ["accepted", "limit"])
        self.assertEqual(
            checks["accepted_before_crash"]["observed"],
            {"before_settlement": "unknown", "after_settlement": "paid", "payouts": [("A", 42, 0, 60)]},
        )
        self.assertEqual(
            checks["absence_and_delayed_worker"]["observed"], ["unknown", "unknown", "unknown", "not_paid"]
        )

    def test_refund_stale_dispatch_counterexample(self):
        report = replay(
            "refund", REFUND + " A queued retry sends after the outage.",
            dict(REFUND_CLAIMS, dispatch=["check_before_queue", "A queued retry sends after the outage."]),
        )
        self.assertEqual(report["status"], "counterexample")
        self.assertEqual(
            report["checks"]["accepted_before_crash"]["observed"]["payouts"],
            [("A", 42, 0, 60), ("A", 42, 72, 60)],
        )

    def test_each_reference_exposes_its_negative_controls(self):
        for case in ("hotel", "refund", "warehouse"):
            with self.subTest(case=case):
                report = replay(case)
                self.assertEqual(report["scope"], "reference_implementation")
                self.assertEqual(report["status"], "fixture_passed")
                self.assertTrue(report["controls"])
                for name, checks in report["controls"].items():
                    with self.subTest(control=name):
                        self.assertTrue(any(not check["passed"] for check in checks.values()))

    def test_retry_cannot_turn_a_recorded_refusal_into_success(self):
        case = "food-pantry-pickup"
        correct = replay(case)
        self.assertEqual(correct["status"], "fixture_passed")
        self.assertEqual(correct["checks"]["capacity_returns"]["observed"], ["refused", "refused", 12])
        self.assertEqual(correct["checks"]["storage_fault"]["observed"], [12, 0])
        answer = "Lock before lookup. On a shortage roll back everything."
        bad = replay(case, answer, {"refusal": ["rollback_receipt", answer],
                                    "retry": ["guard_then_lookup", "Lock before lookup."]})
        self.assertEqual(bad["status"], "counterexample")
        self.assertEqual(bad["checks"]["capacity_returns"]["observed"], ["refused", "accepted", 0])

    def test_receipt_lookup_precedes_allocation_under_the_same_guard(self):
        case = "food-pantry-pickup"
        report = replay(case)
        self.assertEqual(report["checks"]["overlapping_copies"]["observed"], [12, 1])
        stale = report["controls"]["retry=unguarded_lookup"]
        self.assertEqual(stale["overlapping_copies"]["observed"], [0, 2])
        self.assertFalse(stale["overlapping_copies"]["passed"])

    def test_approval_must_be_fresh_at_approval_and_use(self):
        case = "marionette-repair-estimate-review"
        report = replay(case)
        self.assertEqual(report["status"], "fixture_passed")
        self.assertEqual(report["checks"]["approved_then_edited"]["observed"], "blocked")
        self.assertEqual(report["checks"]["edited_before_approval"]["observed"], "blocked")
        self.assertEqual(report["checks"]["unchanged"]["observed"], "started")
        for name, checks in report["controls"].items():
            with self.subTest(name=name):
                self.assertTrue(any(not check["passed"] for check in checks.values()))

    def test_replacement_checks_start_and_saves_the_old_assignment(self):
        report = replay("court-interpreter-desk")
        self.assertEqual(report["status"], "fixture_passed")
        self.assertEqual(report["checks"]["before_start"]["observed"], ["B", [["A", "conflict"]]])
        for name, case in (("phase=serialized_only", "after_start"),
                           ("history=append_new", "before_start"),
                           ("reason=allow_spaces", "blank_reason")):
            with self.subTest(control=name):
                self.assertFalse(report["controls"][name][case]["passed"])

    def test_quota_guard_must_cover_different_tools(self):
        report = replay("equipment-loan-refactor")
        self.assertEqual(report["status"], "fixture_passed")
        self.assertEqual(set(report["checks"]), {"AABB", "BBAA"})
        answer = "Lock each tool independently before counting."
        result = replay("equipment-loan-refactor", answer, {"quota": ["tool_lock_only", answer]})
        self.assertEqual(result["status"], "counterexample")
        self.assertEqual(result["checks"]["ABAB"]["observed"], 4)
        self.assertEqual(sum(r["passed"] for r in result["checks"].values()), 2)

    def test_warehouse_competing_connections_and_persistence(self):
        report = replay("warehouse")
        checks = report["checks"]
        control = report["controls"]["unguarded_preview"]
        self.assertEqual(checks["both_clients_saw_last_unit"]["observed"], [1, 1])
        self.assertEqual(checks["one_winner"]["observed"], ["accepted", "unavailable"])
        self.assertEqual(checks["one_persisted_reservation"]["observed"], 1)
        self.assertTrue(checks["failed_write_rolled_back"]["passed"])
        self.assertTrue(checks["persisted_stock_by_warehouse_sku"]["passed"])
        self.assertTrue(checks["duplicate_replays_committed_result"]["passed"])
        self.assertTrue(checks["changed_intent_rejected"]["passed"])
        self.assertTrue(checks["replay_does_not_add_reservations"]["passed"])
        self.assertEqual(control["one_winner"]["observed"], ["accepted", "accepted"])
        self.assertEqual(control["one_persisted_reservation"]["observed"], 2)


if __name__ == "__main__":
    unittest.main()
