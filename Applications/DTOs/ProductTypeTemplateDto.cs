namespace Applications.DTOs
{
    public class ProductTypeTemplateDto : BaseEntityDto
    {
        public int ProductTypeTemplateId { get; set; }
        public int ProductTypeId { get; set; }
        public int TestPropertyCategoryId { get; set; }
        public int TestPropertyId { get; set; }
        public int RowNumber { get; set; }

        public ProductTypeDto ProductType { get; set; }
        public TestPropertyDto TestProperty { get; set; }
        public TestPropertyCategoryDto TestPropertyCategory { get; set; }
    }
}
