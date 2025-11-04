namespace CuttingPortalApi.Models
{
    public class NetworkNode
    {
        public int Network_Element_Key { get; set; }
        public string Network_Element_Name { get; set; }
        public string Network_Element_Type_Name { get; set; }

        public bool HasChildren { get; set; }
    }
}
