namespace InterfaceExamples;

internal class Science : IScience
{
    void IPhysics.ApplyGravity()
    {
        throw new NotImplementedException();
    }

    void IChemistry.ConductExperiment()
    {
        throw new NotImplementedException();
    }

    void IBiology.ObserveSpecimen()
    {
        throw new NotImplementedException();
    }
}
