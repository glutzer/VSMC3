using System.Collections.Generic;

namespace VSMC3;

/// <summary>
/// Cube in a model. May have children.
/// </summary>
public class Cube
{
    public List<Cube> Children { get; } = new();
}