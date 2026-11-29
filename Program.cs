// СОЗДАНИЕ КАРТИН И СПИСОКА
Art art1 = new Art("Волга      ", "     Лена Шарова", 1999);
Art art2 = new Art("Цветы", "Врангель", 1987);
Art art3 = new Art("Деревья на закате", "Галина Левиченко", 2001);
Art art4 = new Art("Рассвет", "Александр Петров", 2025);

List<Art> arts = new List<Art>();
arts.Add(art1);
arts.Add(art2);
arts.Add(art3);
arts.Add(art4);

Console.WriteLine("все картины:");
foreach (var art in arts) {
    art.Print();
}

// // ИЗМЕНЕНИЕ ДАННЫХ КАРТИН
// art1.ChangePlace("в лувре");
// art3.ChangeYear(2222);
// art2.ChangeYear(1300);

// Console.WriteLine("после изменений:");
// foreach (Art art in arts) {
//     art.Print();
// }

// // ПОИСК САМОЙ ПОЗДНЕЙ КАРТИНЫ
// Art latestArt = arts[0];
// foreach (Art art in arts) {
//     if (art.Year > latestArt.Year) {
//         latestArt = art;
//     }
// }
// Console.WriteLine($"самая поздняя картина: {latestArt.Name} ({latestArt.Year})");



// // ПЕРВАЯ И ПОСЛЕДНЯЯ КАРТИНА В СПИСКе
// if (arts.Count() > 0) {
//     Console.WriteLine($"первый: {arts[0].Name}");
//     Console.WriteLine($"последний: {arts[arts.Count() - 1].Name}");
// }

// // ОПИСАНИЕ КАРТИНЫ
// art1.ChangeDiscription("Лена Шарова создала эту картину в году 1999 в рамках проекта «Волга»");
// Console.WriteLine(art1.GetDiscription());






// // ДОБАВЛЕНИЕ КАРТИН В ГАЛЕРЕЮ С ПРОВЕРКОЙ
// Gallery gallery = new Gallery();

// bool isAdded = gallery.AddArt(art1);
// if (isAdded) {
//     Console.WriteLine($"картина {art1.Name} добавлена в галерею");
// } else {
//     Console.WriteLine($"картина {art1.Name} не добавлена");
// }


// isAdded = gallery.AddArt(art2);
// if (isAdded) {
//     Console.WriteLine($"картина {art2.Name} добавлена в галерею");
// } else {
//     Console.WriteLine($"картина {art2.Name} не добавлена");
// }

// isAdded = gallery.AddArt(art1);
// if (isAdded) {
//     Console.WriteLine($"картина {art1.Name} добавлена в галерею");
// } else {
//     Console.WriteLine($"картина {art1.Name} уже есть в галерее дубликат не добавлен");
// }




// // ПОИСК КАРТИНЫ
// Art? found = gallery.FindArtByName("цветы");
// if (found != null) {
//     Console.WriteLine($"картина найдена: {found.Name} от {found.Author}");
// } else {
//     Console.WriteLine("картина не найдена");
// }



// Art? notFound = gallery.FindArtByName("море");
// if (notFound != null) {
//     Console.WriteLine($"картина найдена: {notFound.Name}");
// } else {
//     Console.WriteLine("картина не найдена");
// }


// // УДЛЕНИЕ КАРТИНЫ С ПРОВЕРКОЙ КОЛва ДО И ПОСЛЕ
// Console.WriteLine($"картин в галерее до удаления: {gallery.Arts.Count}");

// bool isRemoved = gallery.RemoveArtByName("цветы");
// if (isRemoved) {
//     Console.WriteLine("картина удалена");
// } else {
//     Console.WriteLine("картина не удалена");
// }



// isRemoved = gallery.RemoveArtByName("море");
// if (isRemoved) {
//     Console.WriteLine("картина удалена");
// } else {
//     Console.WriteLine("картина не удалена");
// }

// Console.WriteLine($"картин в галерее после удаления: {gallery.Arts.Count}");

// // ВЫВОД ВСЕЙ ГАЛЕРЕИ
// gallery.PrintAllArts();


// ВЫСТАВКА АУК
Gallery gallery = new Gallery();
gallery.AddArts(arts);

Vistavka vistavka = new Vistavka("Природа", "Картины про природу", 1);
Auction auction = new Auction("Торги");

vistavka.AddArt(art2);

Console.WriteLine("1. успешный старт: " + auction.AddLot(art1, 5000, vistavka));
Console.WriteLine("2. отказ (картина на выставке): " + auction.AddLot(art2, 4000, vistavka));
Console.WriteLine("3. успешное завершение: " + auction.SellArt(art1, 6000));
Console.WriteLine("4. отказ повтора: " + auction.SellArt(art1, 7000));

// ПРОВЕРКА ЧТО В КОНТЕЙНЕРЕ ВСЕ ПОМЕНЯЛОСЬ
Console.WriteLine();
Console.WriteLine("проверка галереи после торгов:");
gallery.PrintAllArts();

Console.WriteLine("5. повторный старт (уже на торгах): " + auction.AddLot(art1, 6000, vistavka));   // False
Console.WriteLine("6. продажа дешевле старта: " + auction.SellArt(art1, 3000));                    // False
Console.WriteLine("7. отмена проданного лота: " + auction.CancelLot(art1));                        // False

Console.WriteLine("8. старт второго лота: " + auction.AddLot(art3, 2000, vistavka));               // True
Console.WriteLine("9. отмена открытого лота: " + auction.CancelLot(art3));                         // True
Console.WriteLine("10. отмена ещё раз: " + auction.CancelLot(art3));                               // False
Console.WriteLine("11. старт после отмены: " + auction.AddLot(art3, 2500, vistavka));              // True

Console.WriteLine();
Console.WriteLine("лоты аукциона:");
auction.PrintLots();
