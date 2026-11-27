namespace PaintCatalogue_WebAPI.DataModel.Entities;

public interface IEntity<Tkey>
{
    Tkey Id {get; set;}
}