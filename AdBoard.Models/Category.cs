namespace ModelsSpace
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        //0 - категория верхнего уровня, иначе Id родительской категории
        public int ParentId { get; set; }
    }
}
