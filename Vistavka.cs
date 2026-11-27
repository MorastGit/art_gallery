public class Vistavka
{
    public string Name { get; private set; }
    public string Description { get; private set; }
    public int Zal { get; private set; }

    private List<Art> _arts = new List<Art>();
    public IReadOnlyList<Art> Arts { get { return _arts; } }

    public Vistavka(string name, string description, int zal)
    {
        Name = name;
        Description = description;
        Zal = zal;
    }

    public bool IsArtExhibited(Art art)
    {
        if (art == null)
        {
            return false;
        }

        foreach (Art item in _arts)
        {
            if (item == art)
            {
                return true;
            }
        }
        return false;
    }

    public bool AddArt(Art art)
    {
        if (art == null)
        {
            return false;
        }

        if (IsArtExhibited(art) || art.Place == "Продана")
        {
            return false;
        }

        _arts.Add(art);
        art.ChangePlace($"На выставке {Name} (Зал {Zal})");
        return true;
    }

    public bool RemoveArt(Art art)
    {
        if (art == null)
        {
            return false;
        }

        for (int i = 0; i < _arts.Count; i++)
        {
            if (_arts[i] == art)
            {
                _arts.RemoveAt(i);
                art.ChangePlace("В нашей галерее");
                return true;
            }
        }
        return false;
    }
}
