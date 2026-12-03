namespace InterfaceExamples;

internal interface IScience : IPhysics, IChemistry,IBiology
{
    public string ConductResearch()
    {
        return "Conduction research in physics, chemistry, biology:";
    }

}
