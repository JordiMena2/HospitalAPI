namespace HospitalAPI.IntegrationTests;

[CollectionDefinition(Nombre)]
public class ApiCollection : ICollectionFixture<HospitalApiFactory>
{
    public const string Nombre = "Api";
}