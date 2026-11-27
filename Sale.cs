public class Auction
{
    public string Name { get; private set; }

    private List<Art> _lots = new List<Art>();
    private List<int> _prices = new List<int>();
    private List<Art> _soldArts = new List<Art>();

    public Auction(string name)
    {
        Name = name;
    }

    public bool IsOnAuction(Art art)
    {
        if (art == null)
        {
            return false;
        }

        foreach (Art i in _lots)
        {
            if (i == art)
            {
                return true;
            }
        }
        return false;
    }

    public bool IsArtSold(Art art)
    {
        if (art == null)
        {
            return false;
        }

        if (art.Place == "Продана")
        {
            return true;
        }


        foreach (Art i in _soldArts)
        {
            if (i == art)
            {
                return true;
            }
        }

        return false;
    }

    public bool AddLot(Art art, int startPrice, Vistavka vistavka)
    {
        if (art == null || startPrice <= 0)
        {
            return false;
        }

        if (IsArtSold(art))
        {
            return false;
        }

        if (IsOnAuction(art))
        {
            return false;
        }

        if (vistavka != null && vistavka.IsArtExhibited(art))
        {
            return false;
        }

        _lots.Add(art);
        _prices.Add(startPrice);
        art.ChangePlace($"На аукционе {Name} (Стартовая цена: {startPrice})");
        return true;
    }

    public bool SellArt(Art art, int dengi)
    {
        if (art == null)
        {
            return false;
        }

        for (int i = 0; i < _lots.Count; i++)
        {
            if (_lots[i] == art)
            {
                int startPrice = _prices[i];

                if (dengi >= startPrice)
                {
                    art.ChangePlace("Продана");
                    _soldArts.Add(art);

                    
                    _lots.RemoveAt(i);
                    _prices.RemoveAt(i);

                    return true; 
                }

                return false; 
            }
        }

        return false; 
    }
}
