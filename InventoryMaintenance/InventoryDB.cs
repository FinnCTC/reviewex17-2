namespace InventoryMaintenance
{
	public static class InventoryDB
	{
		private const string Path = @"..\..\..\InventoryItems.dat";

        public static List<InventoryItem> GetItems()
		{
            // create the list
            

            using BinaryReader binaryIn = new(new FileStream(Path, FileMode.OpenOrCreate, FileAccess.Read));

            List<InventoryItem> items = new();
            while(binaryIn.PeekChar() != -1)
            {
                InventoryItem item = new()
                {
                    ItemNo = binaryIn.ReadInt32(),
                    Description = binaryIn.ReadString(),
                    Price = binaryIn.ReadDecimal()
                };
                items.Add(item);
            }
            return items;
		}

		public static void SaveItems(List<InventoryItem> items)
		{
            using BinaryWriter binaryOut = new(new FileStream(Path, FileMode.Create, FileAccess.Write));

            foreach (InventoryItem item in items)
            {
                binaryOut.Write(item.ItemNo);
                binaryOut.Write(item.Description);
                binaryOut.Write(item.Price);
            }
        }
    }
}