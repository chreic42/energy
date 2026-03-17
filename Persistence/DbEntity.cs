using System;
using System.Runtime.CompilerServices;

namespace Persistence;

public class DbEntity
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
}
