public class Art
{
    private string _name = "Без названия";
    public string Name
    {
        get
        {
            return _name;
        }

        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                _name = "Без названия";
                return;
            }

            _name = value.Trim();
        }
    }

    private string _author = "Неизвестно";
    public string Author
    {
        get
        {
            return _author;
        }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                _author = "Неизвестно";
                return;
            }
            _author = value.Trim();
        }
    }

    private int _year;
    public int Year
    {
        get { return _year; }
        private set
        {
            if (value > 2026 || value < 0)
            {
                return;
            }
            _year = value;
        }
    }

    private string _place = "В нашей галерее";
    public string Place
    {
        get { return _place; }
        set { _place = value; }
    }

    private string _discription = "Нет описания";
    public string Discription
    {
        get { return _discription; }
        set { _discription = value; }
    }

    public Art(string name, string author, int year)
    {
        Name = name;
        Author = author;
        Year = year;
    }

    public void Print()
    {
        Console.WriteLine("-------------------");
        Console.WriteLine($"{Name} от {Author} ({Year})");
        Console.WriteLine($"Расположено {Place}");
        Console.WriteLine("-------------------");
        Console.WriteLine();
    }

    public void ChangePlace(string place)
    {
        Place = place;
    }

    public void ChangeYear(int year)
    {
        Year = year;
    }

    public void ChangeDiscription(string discription)
    {
        Discription = discription;
    }

    public string GetDiscription()
    {
        return Discription;
    }
}



public class Gallery
{
    private List<Art> _art_gallery = new List<Art>();

    public IReadOnlyList<Art> Arts { get { return _art_gallery; } }

    public bool AddArt(Art art)
    {
        if (FindArtByName(art.Name) != null)
        {
            return false;
        }
        _art_gallery.Add(art);
        return true;
    }

    public void PrintAllArts()
    {
        foreach (Art art in _art_gallery)
        {
            art.Print();
        }
    }

    public Art? FindArtByName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return null;
        }

        string searchName = name.Trim();

        foreach (Art art in _art_gallery)
        {
            if (string.Equals(art.Name, searchName, StringComparison.OrdinalIgnoreCase))
            {
                return art;
            }
        }

        return null;
    }

    public bool RemoveArtByName(string name)
    {
        Art? artToRemove = FindArtByName(name);
        if (artToRemove != null)
        {
            _art_gallery.Remove(artToRemove);
            return true;
        }
        return false;
    }

    public Art? GetArtsBtYear(int year)
    {
        foreach (Art art in _art_gallery)
        {
            if (art.Year == year)
            {
                return art;
            }
        }
        return null;
    }

    public int AddArts(List<Art> arts)
    {
        int added = 0;
        foreach (Art art in arts)
        {
            if (AddArt(art))
            {
                added++;
            }
        }
        return added;
    }
}