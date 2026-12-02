using System.Collections.Generic;

namespace e_sportsMVC.Models
{
    public class DataTransferModel
    {
        private List<UserModel> m_Users = new List<UserModel>();
        private List<ChampionShipModel> m_ChampionShips = new List<ChampionShipModel>();

        public List<UserModel> Users
        {
            get { return m_Users; }
            set { m_Users = value; }
        }

        public List<ChampionShipModel> ChampionShips
        {
            get { return m_ChampionShips; }
            set { m_ChampionShips = value; }
        }

        public DataTransferModel()
        { }

        public DataTransferModel(List<UserModel> users, List<ChampionShipModel> championShips)
        {
            Users = users;
            ChampionShips = championShips;
        }
    }
}
