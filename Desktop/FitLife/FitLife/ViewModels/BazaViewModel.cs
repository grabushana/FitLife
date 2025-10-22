using System.Collections.Generic;
using FitLife.Models;

namespace FitLife.ViewModels
{
    public class BazaViewModel
    {
        public List<Recept> Recepti { get; }

        public BazaViewModel()
        {
            Recepti = new List<Recept>
            {
                new Recept(
                    "Kikiriki piletina",
                    "https://raport.ba/wp-content/uploads/2024/03/kikiriki-piletina.jpg",
                    750,
                    "Kikiriki piletina je jednostavno i ukusno jelo koje se priprema u nekoliko koraka.\n" +
                    " Prvo, pileće filete izrežite na manje komade i začinite ih solju i biberom.\n" +
                    " Na tavi zagrijte ulje i propržite piletinu dok ne porumeni sa svih strana.\n" +
                    " U drugoj posudi pripremite umak od maslaca od kikirikija, sojinog sosa, kokosovog mlijeka, meda i malo limunovog soka.\n" +
                    " Umak dodajte prženoj piletini i sve dobro promiješajte dok se sastojci ne sjedine. \n" +
                    "Jelo poslužite uz kuhanu rižu i pospite sjeckanim kikirikijem za dodatnu hrskavost.",
                    new[] { "Piletina", "Kikiriki", "So", "biber" }),

                new Recept(
                    "Ruska salata",
                    "https://www.recepti.covermagazin.com/wp-content/uploads/2018/10/ruska_salata_16_9_a.jpg",
                    100,
                    "Ruska salata je klasično predjelo koje se priprema od kuhanog povrća, mesa i majoneze.\n" +
                    " Prvo, skuhajte krompir, mrkvu i grašak, a zatim ih sitno isjeckajte.\n" +
                    " Dodajte nasjeckane kisele krastavce i kuhano meso po želji.\n" +
                    " Sve sastojke pomiješajte u velikoj zdjeli uz dodatak majoneze i začina.\n" +
                    " Dobro ohladite prije posluživanja.",
                    new[] { "Krompir", "Mrkva", "Grašak", "Majoneza" }),

                new Recept(
                    "Maslanica",
                    "https://maminabosanskakuhinja.com/img/maslanica-bg.jpg",
                    800,
                    "Maslanica je tradicionalna pita od tankih jufki premazanih maslacem i pavlakom.\n" +
                    " Prvo razvijte tanke jufke i slažite ih u tepsiju premazujući svaku otopljenim maslacem.\n" +
                    " Posljednji sloj prelijte mješavinom pavlake i malo mineralne vode.\n" +
                    " Pitu pecite u prethodno zagrijanoj rerni dok ne dobije zlatnu boju.\n" +
                    " Poslužite je toplo uz jogurt.",
                    new[] { "Jufka", "Maslac", "Pavlaka", "Mineralna voda" }),

                new Recept(
                    "Kuhana piletina",
                    "https://finirecepti.net.hr/wp-content/uploads/2015/02/przena-kuhana-piletina-img.jpg",
                    500,
                    "Kuhana piletina je lagano i zdravo jelo pripremljeno kuhanjem pilećeg mesa u začinjenoj vodi.\n" +
                    " Stavite pileće meso u lonac i prelijte ga vodom.\n" +
                    " Dodajte povrće poput mrkve, celera i luka za dodatni okus.\n" +
                    " Kuhajte dok meso ne postane mekano.\n" +
                    " Poslužite uz prilog poput krompira ili povrća.",
                    new[] { "Piletina", "Mrkva", "Celer", "Luk" }),

                new Recept(
                    "Begova corba",
                    "https://www.womeninadria.ba/wp-content/uploads/2023/03/begova_corba.jpg",
                    200,
                    "Begova čorba je tradicionalna bosanska juha bogata povrćem i mesom.\n" +
                    " U lonac dodajte meso, mrkvu, okru, peršun i malo bijelog luka.\n" +
                    " Kuhajte dok meso ne omekša, a zatim dodajte zapršku i začine.\n" +
                    " Na kraju, poslužite uz limun za dodatnu svježinu.",
                    new[] { "Meso", "Okra", "Mrkva", "Bijeli luk" }),

                new Recept(
                    "Peceni krompir",
                    "https://n1info.ba/wp-content/uploads/2021/09/26/1632649694-pexels-pixabay-273825-750x499.jpg",
                    500,
                    "Pečeni krompir je ukusan i jednostavan prilog pripremljen u rerni.\n" +
                    " Krompir ogulite i narežite na kriške ili kockice.\n" +
                    " Prelijte ga maslinovim uljem, dodajte so, biber i začinsko bilje po ukusu.\n" +
                    " Pecite u zagrijanoj rerni dok krompir ne postane zlatno smeđi i hrskav.",
                    new[] { "Krompir", "Maslinovo ulje", "So", "Biber" }),

                new Recept(
                    "Pizza",
                    "https://upload.wikimedia.org/wikipedia/commons/thumb/9/91/Pizza-3007395.jpg/1200px-Pizza-3007395.jpg",
                    800,
                    "Pizza je popularno jelo sa tijestom, umakom od paradajza i raznim dodacima.\n" +
                    " Razvijte tijesto i premažite ga umakom od paradajza.\n" +
                    " Dodajte naribani sir i omiljene dodatke poput šunke, gljiva ili povrća.\n" +
                    " Pecite u rerni dok se sir ne otopi i tijesto postane hrskavo.",
                    new[] { "Tijesto", "Paradajz sos", "Sir", "Dodaci" }),

                new Recept(
                    "Kupusna kalja",
                    "https://tuzlanska.ba/wp-content/uploads/2021/04/11-Bosanska-kalja.jpg",
                    300,
                    "Kupusna kalja je jednostavno jelo pripremljeno od kuhanog kupusa i mesa.\n" +
                    " Nasjeckajte kupus i dodajte ga u lonac sa mesom.\n" +
                    " Dodajte začine poput soli, bibera i paprike.\n" +
                    " Kuhajte dok kupus ne omekša, a jelo postane ukusno.",
                    new[] { "Kupus", "Meso", "So", "Biber" }),

                new Recept(
                    "Teleca peka",
                    "https://img.24sata.hr/8ko1VlUxf7P5oUkutoJi6vLtTqY=/0x1264:2667x3401/622x0/media/images/2017-13/peka-trilj07_ivc_190415.jpg",
                    600,
                    "Teleća peka je specijalitet pripremljen od mesa i povrća pečenih ispod sača.\n" +
                    " Teletinu i povrće poput krompira, luka i mrkve stavite u tepsiju.\n" +
                    " Dodajte maslinovo ulje, začine i prelijte s malo vode.\n" +
                    " Pecite dok sve ne dobije zlatnu boju i postane sočno.",
                    new[] { "Teletina", "Krompir", "Luk", "Maslinovo ulje" }),

                new Recept(
                    "Avokado tost",
                    "https://d2lswn7b0fl4u2.cloudfront.net/photos/pg-avocado-toast-1629717043.jpg",
                    200,
                    "Avokado tost je brz i zdrav obrok pripremljen od hljeba i avokada.\n" +
                    " Prepecite kriške hljeba dok ne postanu hrskave.\n" +
                    " Avokado izgnječite i začinite solju, biberom i limunovim sokom.\n" +
                    " Premažite avokado preko hljeba i pospite sjemenkama po želji.",
                    new[] { "Hljeb", "Avokado", "So", "Limun" }),

                new Recept(
                    "Sirnica",
                    "https://bosanskakuhinja.ba/img/s/1100x618/upload/images/recipes/1725/af5ed42f017caa361c5923e4c07a90f8.jpg",
                    400,
                    "Sirenica je pita punjena sirom koja se peče u rerni.\n" +
                    " Razvijte tijesto i preklapajte slojeve sa mješavinom sira i pavlake.\n" +
                    " Završni sloj premažite pavlakom i pecite dok ne porumeni.\n" +
                    " Poslužite toplo uz jogurt.",
                    new[] { "Tijesto", "Sir", "Pavlaka", "Jogurt" }),

                new Recept(
                    "Pastrmka",
                    "https://perucac.rs/wp-content/uploads/2020/06/kuvana-pastrmka-min.jpg",
                    400,
                    "Pastrmka je zdravo jelo koje se priprema pečenjem u rerni.\n" +
                    " Pastrmku očistite, začinite solju, biberom i limunovim sokom.\n" +
                    " Dodajte maslinovo ulje i začinsko bilje, pa pecite dok ne porumeni.\n" +
                    " Poslužite uz krompir ili povrće.",
                    new[] { "Pastrmka", "Limun", "Maslinovo ulje", "Začinsko bilje" }),

                new Recept(
                    "Palacinke",
                    "https://i.ytimg.com/vi/sXqqc9RTYHI/maxresdefault.jpg",
                    800,
                    "Palačinke su omiljeni desert koji se priprema od smjese od brašna, mlijeka i jaja.\n" +
                    " Pomiješajte sastojke u glatko tijesto i pržite palačinke na tavi.\n" +
                    " Premažite ih čokoladom, džemom ili drugim punjenjem po želji.\n" +
                    " Poslužite toplo ili hladno.",
                    new[] { "Brašno", "Mlijeko", "Jaja", "Punjenje" }),

                new Recept(
                    "Mahune",
                    "https://miss7mama.24sata.hr/media/img/54/8c/61b3c770834d3e664c33.jpeg",
                    150,
                    "Mahune su lagano jelo pripremljeno kuhanjem svježih mahuna.\n" +
                    " Operite mahune i kuhajte ih u slanoj vodi dok ne omekšaju.\n" +
                    " Dodajte malo maslinovog ulja i bijelog luka za aromu.\n" +
                    " Poslužite uz glavno jelo ili kao lagani obrok.",
                    new[] { "Mahune", "So", "Maslinovo ulje", "Bijeli luk" }),
        };
        }
    }
}