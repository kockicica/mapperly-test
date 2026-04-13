// See https://aka.ms/new-console-template for more information


var mapper = new Mapper();

var guid =  Guid.NewGuid();

var source = new Model.Scenario {
    Id = guid, AudioFileName = "name", AudioFilePath = "path", Description = "desc", Name = "name",
    Actions = [new() { Id = guid, Name = "action name", Duration = 100, Required = true}]
};

var target = mapper.ModelToEntity(source);
Console.WriteLine(target.Id);
Console.WriteLine(source.Id);

target = mapper.ModelToEntity(source, source.Id);
Console.WriteLine(target.Id);
Console.WriteLine(source.Id);
