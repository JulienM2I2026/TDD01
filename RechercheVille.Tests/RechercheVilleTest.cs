using RechercheVilleExo;
using System.Text;
using static System.Net.WebRequestMethods;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace RechercheVilleExo.Tests;

[TestClass]
public class RechercheVilleTest
{
    private  RechercheVille _rechercheVille = new RechercheVille();

    [TestMethod]
    [DataRow("a")]
    public void WhenRechercher_Search_Less2Letters_NotFoundException(string search)
    {
        Assert.ThrowsExactly<ArgumentException>(() => _rechercheVille.Rechercher(search));
    }


    [TestMethod]
    [DataRow("Va", new string[] { "Valence", "Vancouver" })]
    [DataRow("ris", new string[] { "Paris" })]
    public void WhenRechercher_Search_More2Letters_Then_GiveTown(string search, string[] expectedTowns)
    {
        var result = _rechercheVille.Rechercher(search);
        CollectionAssert.AreEqual(expectedTowns, result);
    }

    [TestMethod]
    [DataRow("va", new string[] { "Valence", "Vancouver" })]
    [DataRow("RIS", new string[] { "Paris" })]
    public void WhenRechercher_Search_Insensitive_case(string search, string[] expectedTowns)
    {
        var result = _rechercheVille.Rechercher(search);
        CollectionAssert.AreEqual(expectedTowns, result);
    }

    [TestMethod]
    public void WhenRechercher_Search_Asterisk_Then_AllTowns()
    {
        var result =  _rechercheVille.Rechercher("*");
        CollectionAssert.AreEquivalent(result, _rechercheVille._villes);
    }
}

