using System;
using System.Collections.Generic;
using System.Text;

namespace RechercheVilleExo
{
    public class RechercheVille
    {
        public List<string> _villes = new List<string> {"Paris", "Budapest", "Skopje", "Rotterdam", "Valence", "Vancouver", "Amsterdam", "Vienne", "Sydney", "New York", "Londres", "Bangkok", "Hong Kong", "Dubaï", "Rome", "Istanbul" };

        public List<string> Rechercher(string mot)
        {
            if (mot == "*") return _villes;

            if (string.IsNullOrWhiteSpace(mot) || mot.Length < 2)
                throw new ArgumentException("Le terme doit contenir au moins 2 caractères.", nameof(mot));

            List<string> result = _villes.Where(v => v.Contains(mot, StringComparison.OrdinalIgnoreCase)).ToList();
            return result;
        }
    }
}
