# Incident 2026-11-30: publishing failed with NotSupportedException

A configuration change passed the bundled template store to `ReportPublisher` instead of the output store.
Nothing caught it until the nightly publish job threw `NotSupportedException: Bundled templates are read-only.`
