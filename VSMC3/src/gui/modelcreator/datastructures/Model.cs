using System.Collections.Generic;

namespace VSMC3;

/// <summary>
/// Model active in the model creator. Can be imported/exported.
/// </summary>
public class Model
{
    public List<Cube> TopLevelCubes { get; } = new();

    public Model()
    {

    }
}