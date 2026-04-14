
using Riok.Mapperly.Abstractions;

[Mapper]
public partial class Mapper
{
    [MapperIgnoreSource(nameof(@Model.Scenario.Id))]
    public partial Data.Scenario? ModelToEntity(Model.Scenario? source, Guid? id=null);
    
    
}