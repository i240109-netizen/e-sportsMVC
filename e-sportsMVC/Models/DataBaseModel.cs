using System.Text.Json;
using System.Xml.Serialization;

namespace e_sportsMVC.Models
{
    public static class DataBaseModel
    {
        private static List<UserModel> m_Users = new List<UserModel>();
        private static List<ChampionShipModel> m_ChampionShips = new List<ChampionShipModel>();
        private static List<int> m_UsersIDs = new List<int>();
        private static List<int> m_MatchsIDs = new List<int>();
        private static List<int> m_PlayersIDs = new List<int>();
        private static List<int> m_TeamsIDs = new List<int>();
        private static List<int> m_TournamentsIDs = new List<int>();

        private static List<MatchModel> testMatchs = new List<MatchModel>()
        {
            new MatchModel
            {
                ID = "1", TournamentID = "T000", Date = DateTime.Now.AddDays(-1),
                TeamAID = "Team Alpha", TeamBID = "Team Beta", ResultA = 2, ResultB = 1,
                State = MatchModel.enumState.Finished
            },
            new MatchModel
            {
                ID = "2", TournamentID = "T001", Date = DateTime.Now.AddHours(2),
                TeamAID = "Team Gamma", TeamBID = "Team Delta", ResultA = 0, ResultB = 0,
                State = MatchModel.enumState.InProgress
            },
            new MatchModel
            {
                ID = "3", TournamentID = "T002", Date = DateTime.Now.AddDays(3),
                TeamAID = "Team Omega", TeamBID = "Team Zeta", ResultA = 8, ResultB = 5,
                State = MatchModel.enumState.NotStarted
            }
        };

        public static List<int> UsersIDs { get { return m_UsersIDs; } set { m_UsersIDs = value; } }
        public static List<int> MatchsIDs { get { return m_MatchsIDs; } set { m_MatchsIDs = value; } }
        public static List<int> PlayersIDs { get { return m_PlayersIDs; } set { m_PlayersIDs = value; } }
        public static List<int> TeamsIDs { get { return m_TeamsIDs; } set { m_TeamsIDs = value; } }
        public static List<int> TournamentsIDs { get { return m_TournamentsIDs; } set { m_TournamentsIDs = value; } }

        public static List<UserModel> Users
        {
            get { return m_Users; }
            set { m_Users = value; }
        }

        public static List<ChampionShipModel> ChampionShips
        {
            get { return m_ChampionShips; }
            set { m_ChampionShips = value; }
        }

        public static void StartData()
        {
            if (Users.Count == 0)
            {
                Users = new List<UserModel>()
                {
                    new UserModel(1, "Admin", "Admin@gmail.com", UserModel.enumRole.Admin),
                    new UserModel(2, "Captain", "Captain@gmail.com", UserModel.enumRole.Captain),
                    new UserModel(3, "User", "User@gmail.com", UserModel.enumRole.User)
                };
            }

            ChampionShips = new List<ChampionShipModel>()
            {
                new ChampionShipModel(1, "EASports", "2026", new List<TournamentModel>
                {
                    new TournamentModel(1, 1, "Tournament 1", "GTA VI", TournamentModel.enumState.InProgress, new List<TeamModel>
                    {
                        new TeamModel(1, 1, "Team A", "Moon", new List<PlayerModel>
                        {
                            new PlayerModel(1, 1, "Dude", "BestPlayerAlive2009", 17, new List<int>{50, 50}),
                            new PlayerModel(2, 1, "SecondDude", "AlmostBestPlayerAlive2010", 16, new List<int>{0, 49})
                        }),
                        new TeamModel(2, 3, "Team A", "Moon", new List<PlayerModel>
                        {
                            new PlayerModel(3, 2, "JustName", "JustPlayer", 20, new List<int>{12, 88}),
                            new PlayerModel(4, 2, "Who", "Who's There?", 23, new List<int>{23, 11})
                        })
                    }, new List<MatchModel>(testMatchs)
                    )
                })
            };
        }

        public static void ExportDataJson(string path = "export.json")
        {
            DataTransferModel data = new DataTransferModel(Users, ChampionShips);
            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(data, options);
            File.WriteAllText(path, jsonString);
            Console.WriteLine(Path.GetFullPath(path));
        }

        public static void ExportDataXML(string path = "export.xml")
        {
            DataTransferModel data = new DataTransferModel(Users, ChampionShips);
            XmlSerializer serializer = new XmlSerializer(typeof(DataTransferModel));

            using (FileStream stream = new FileStream(path, FileMode.Create))
            {
                serializer.Serialize(stream, data);
            }

            Console.WriteLine(Path.GetFullPath(path));
        }

        public static void ImportDataJson(string path = "export.json")
        {
            string jsonString = File.ReadAllText(path);
            DataTransferModel? data = JsonSerializer.Deserialize<DataTransferModel>(jsonString);

            if (data == null || data.Users == null || data.ChampionShips == null)
                throw new InvalidDataException("O ficheiro JSON não contém dados válidos.");

            Users = data.Users;
            ChampionShips = data.ChampionShips;
        }

        public static void ImportDataXML(string path = "export.xml")
        {
            XmlSerializer serializer = new XmlSerializer(typeof(DataTransferModel));

            using (FileStream stream = new FileStream(path, FileMode.Open))
            {
                DataTransferModel? data = serializer.Deserialize(stream) as DataTransferModel;

                if (data == null || data.Users == null || data.ChampionShips == null)
                    throw new InvalidDataException("O ficheiro XML não contém dados válidos.");

                Users = data.Users;
                ChampionShips = data.ChampionShips;
            }
        }
    }
}
