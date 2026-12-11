// T15 changes the SOLVER_UNO_KEY environment variable, so tests run one at a time.
[assembly: Xunit.CollectionBehavior(DisableTestParallelization = true)]
