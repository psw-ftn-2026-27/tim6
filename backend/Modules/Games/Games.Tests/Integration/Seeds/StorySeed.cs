using Games.Domain.Challenges;
using Games.Domain.Quizzes;
using Games.Domain.Stories;

namespace Games.Tests.Integration.Seeds;

internal static class StorySeed
{
    public static readonly Story DraftWithoutEpisodesMissingFinalText;
    public static readonly Story CompleteDraftClockmaker;
    public static readonly Story IncompleteDraftFerryman;
    public static readonly Story PublishedPainter;
    public static readonly Story RetiredMusician;
    public static readonly Story ArchivedPostman;
    // Started by an explorer before it was archived, see StoryPlaySeed.
    public static readonly Story ArchivedGardener;

    static StorySeed()
    {
        DraftWithoutEpisodesMissingFinalText = new("Zaboravljeni kaldrmar", 40, 0, null);

        CompleteDraftClockmaker = new("Tajna časovničara", 80, 3, "Časovničar je ostavio poslednji sat gradu.");
        CompleteDraftClockmaker.AddEpisode(new EpisodeContent("Stari sat", "Sat na tvrđavi je stao u ponoć.",
            new Location(45.2517, 19.8619),
            new Question("Koja kazaljka je duža na satu?", [new AnswerOption("Ona za sate", true), new AnswerOption("Ona za minute", false)]), null));
        CompleteDraftClockmaker.AddEpisode(new EpisodeContent("Radionica", "U radionici je ostalo samo pismo.",
            new Location(45.2551, 19.8452),
            new Question("Šta piše iznad vrata?", [new AnswerOption("Časovničar", true), new AnswerOption("Obućar", false)]), 20));
        CompleteDraftClockmaker.AddEpisode(new EpisodeContent("Poslednji otkucaj", "Pismo vodi do katedrale.",
            new Location(45.2553, 19.8449),
            new Question("Koliko tornjeva ima katedrala?", [new AnswerOption("Jedan", true), new AnswerOption("Tri", false)]), 30));

        IncompleteDraftFerryman = new("Skeledžija", 60, 5, null);
        IncompleteDraftFerryman.AddEpisode(new EpisodeContent("Pristanište", "Skela više ne dolazi.",
            new Location(45.2548, 19.8552),
            new Question("Šta stoji na pristaništu?", [new AnswerOption("Sidro", true), new AnswerOption("Top", false)]), null));
        IncompleteDraftFerryman.AddEpisode(new EpisodeContent("Druga obala", "Neko maše sa druge obale.", null,
            new Question("Šta se vidi na obali?", [new AnswerOption("Fenjer", true), new AnswerOption("Kula", false)]),
            null));

        PublishedPainter = new("Slikar bez potpisa", 100, 7, "Potpis je bio na poleđini.");
        PublishedPainter.AddEpisode(new EpisodeContent("Prazan ram", "Trag počinje na trgu.",
            new Location(45.2551, 19.8451),
            new Question("Kako se zove trg?", [new AnswerOption("Trg slobode", true), new AnswerOption("Trg mladenaca", false)]), null));
        PublishedPainter.AddEpisode(new EpisodeContent("Skica", "Trag vodi u park.",
            new Location(45.2550, 19.8510),
            new Question("Šta je na jezeru?", [new AnswerOption("Ostrvo", true), new AnswerOption("Most", false)]), 15));
        PublishedPainter.AddEpisode(new EpisodeContent("Potpis", "Trag se završava na keju.",
            new Location(45.2556, 19.8560),
            new Question("Šta je na keju?", [new AnswerOption("Spomenik", true), new AnswerOption("Fontana", false)]), 25));
        PublishedPainter.Publish(new DateTime(2026, 11, 2, 10, 0, 0, DateTimeKind.Utc));

        RetiredMusician = new("Muzičar sa keja", 50, 1, "Melodija je pronašla svoj kraj.");
        RetiredMusician.AddEpisode(new EpisodeContent("Prva nota", "Trag počinje na trgu.",
            new Location(45.2551, 19.8451),
            new Question("Kako se zove trg?", [new AnswerOption("Trg slobode", true), new AnswerOption("Trg mladenaca", false)]), null));
        RetiredMusician.AddEpisode(new EpisodeContent("Druga nota", "Trag vodi u park.",
            new Location(45.2550, 19.8510),
            new Question("Šta je na jezeru?", [new AnswerOption("Ostrvo", true), new AnswerOption("Most", false)]), 10));
        RetiredMusician.AddEpisode(new EpisodeContent("Treća nota", "Trag se završava na keju.",
            new Location(45.2556, 19.8560),
            new Question("Šta je na keju?", [new AnswerOption("Spomenik", true), new AnswerOption("Fontana", false)]), 10));
        RetiredMusician.Publish(new DateTime(2026, 10, 5, 8, 30, 0, DateTimeKind.Utc));
        RetiredMusician.Retire();

        ArchivedPostman = new("Poštar i pismo", 30, 2, "Pismo je najzad stiglo.");
        ArchivedPostman.AddEpisode(new EpisodeContent("Koverta", "Trag počinje na trgu.",
            new Location(45.2551, 19.8451),
            new Question("Kako se zove trg?", [new AnswerOption("Trg slobode", true), new AnswerOption("Trg mladenaca", false)]), null));
        ArchivedPostman.AddEpisode(new EpisodeContent("Marka", "Trag vodi u park.",
            new Location(45.2550, 19.8510),
            new Question("Šta je na jezeru?", [new AnswerOption("Ostrvo", true), new AnswerOption("Most", false)]), 5));
        ArchivedPostman.AddEpisode(new EpisodeContent("Adresa", "Trag se završava na keju.",
            new Location(45.2556, 19.8560),
            new Question("Šta je na keju?", [new AnswerOption("Spomenik", true), new AnswerOption("Fontana", false)]), 8));
        ArchivedPostman.Publish(new DateTime(2026, 9, 1, 12, 0, 0, DateTimeKind.Utc));
        ArchivedPostman.Retire();
        ArchivedPostman.Archive();

        ArchivedGardener = new("Baštovan sa tvrđave", 40, 1, "Ruža je ponovo procvetala.");
        ArchivedGardener.AddEpisode(new EpisodeContent("Seme", "Trag počinje na trgu.",
            new Location(45.2551, 19.8451),
            new Question("Kako se zove trg?", [new AnswerOption("Trg slobode", true), new AnswerOption("Trg mladenaca", false)]), null));
        ArchivedGardener.AddEpisode(new EpisodeContent("Pupoljak", "Trag vodi u park.",
            new Location(45.2550, 19.8510),
            new Question("Šta je na jezeru?", [new AnswerOption("Ostrvo", true), new AnswerOption("Most", false)]), 6));
        ArchivedGardener.AddEpisode(new EpisodeContent("Cvet", "Trag se završava na keju.",
            new Location(45.2556, 19.8560),
            new Question("Šta je na keju?", [new AnswerOption("Spomenik", true), new AnswerOption("Fontana", false)]), 9));
        ArchivedGardener.Publish(new DateTime(2026, 9, 10, 12, 0, 0, DateTimeKind.Utc));
        ArchivedGardener.Retire();
        ArchivedGardener.Archive();
    }

    public static Story[] All => [DraftWithoutEpisodesMissingFinalText, CompleteDraftClockmaker, IncompleteDraftFerryman, PublishedPainter, RetiredMusician, ArchivedPostman, ArchivedGardener];
}
