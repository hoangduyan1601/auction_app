namespace AuctionClient.Utils
{
    public static class Protocol
    {
        public const string SEPARATOR = "|";

        // Client to Server
        public const string LOGIN = "LOGIN";
        public const string REGISTER = "REGISTER";
        public const string GET_ROOMS = "GET_ROOMS";
        public const string CREATE_ROOM = "CREATE_ROOM";
        public const string ADD_ITEM = "ADD_ITEM";
        public const string JOIN_ROOM = "JOIN_ROOM";
        public const string LEAVE_ROOM = "LEAVE_ROOM";
        public const string BID = "BID";
        public const string BUY_NOW = "BUY_NOW";
        public const string GET_MY_ITEMS = "GET_MY_ITEMS";
        public const string GET_MY_HISTORY = "GET_MY_HISTORY";

        // Server to Client / Broadcast
        public const string RES_LOGIN = "RES_LOGIN";
        public const string RES_REGISTER = "RES_REGISTER";
        public const string RES_ROOMS = "RES_ROOMS";
        public const string RES_CREATE_ROOM = "RES_CREATE_ROOM";
        public const string RES_ADD_ITEM = "RES_ADD_ITEM";
        public const string BRC_NEW_BID = "BRC_NEW_BID";
        public const string BRC_TIMER = "BRC_TIMER";
        public const string BRC_WARNING = "BRC_WARNING";
        public const string BRC_SOLD = "BRC_SOLD";
        public const string RES_ITEM_INFO = "RES_ITEM_INFO";
        public const string RES_ITEM_QUEUE = "RES_ITEM_QUEUE";
        public const string RES_BID_HISTORY = "RES_BID_HISTORY";
        public const string RES_BUY_NOW = "RES_BUY_NOW";
        public const string RES_MY_ITEMS = "RES_MY_ITEMS";
        public const string RES_MY_HISTORY = "RES_MY_HISTORY";
        public const string ERROR = "ERROR";
    }
}
