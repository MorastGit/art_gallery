public enum AuctionStatus
{
    Open,       
    Sold,       
    Cancelled   
}


public class Lot
{
    public Art Art { get; private set; }
    public int StartPrice { get; private set; }
    public AuctionStatus Status { get; private set; }

    public Lot(Art art, int startPrice) {
        Art = art;
        StartPrice = startPrice;
        Status = AuctionStatus.Open;
    }

    public bool TrySell(int money)
    {
        if (Status != AuctionStatus.Open){
            return false;
        }
        if (money < StartPrice) {
            return false;
        }

        Art.ChangePlace("Продана");
        Status = AuctionStatus.Sold;
        return true;
    }

    public bool TryCancel()
    {
        if (Status != AuctionStatus.Open)
        {
            return false;
        }

        Status = AuctionStatus.Cancelled;
        return true;
    }

    public string GetStatusText() {
        switch (Status) {
            case AuctionStatus.Open:
                return "открыт";
            case AuctionStatus.Sold:
                return "продано";
            case AuctionStatus.Cancelled:
                return "отменён";
            default:
                return "неизвестно";
        }
    }
}


public class Auction {
    public string Name { get; private set; }

    private List<Lot> _lots = new List<Lot>();

    public Auction(string name) {
        Name = name;
    }

    private Lot? FindOpenLot(Art art) {
        if (art == null) {
            return null;
        }

        foreach (Lot lot in _lots) {
            if (lot.Art == art && lot.Status == AuctionStatus.Open) {
                return lot;
            }
        }
        return null;
    }

    public bool IsOnAuction(Art art) {
        return FindOpenLot(art) != null;
    }


    public bool IsArtSold(Art art) {
        if (art == null) {
            return false;
        }

        foreach (Lot lot in _lots) {
            if (lot.Art == art && lot.Status == AuctionStatus.Sold) {
                return true;
            }
        }
        return false;
    }

    public bool AddLot(Art art, int startPrice, Vistavka vistavka) {
        if (art == null || startPrice <= 0) {
            return false;
        }
        if (IsArtSold(art)) {
            return false;
        }
        if (IsOnAuction(art)) {
            return false;
        }
        if (vistavka != null && vistavka.IsArtExhibited(art)) {
            return false;
        }

        _lots.Add(new Lot(art, startPrice));
        art.ChangePlace($"На аукционе {Name} (Стартовая цена: {startPrice})");
        return true;
    }

    public bool SellArt(Art art, int dengi) {
        Lot? lot = FindOpenLot(art);
        if (lot == null) {
            return false;
        }
        return lot.TrySell(dengi);
    }



    public bool CancelLot(Art art) {
        Lot? lot = FindOpenLot(art);
        if (lot == null) {
            return false;
        }
        return lot.TryCancel();
    }

    public void PrintLots() {
        foreach (Lot lot in _lots) {
            Console.WriteLine($"«{lot.Art.Name}»: {lot.GetStatusText()}, стартовая цена {lot.StartPrice}");
        }
    }
}