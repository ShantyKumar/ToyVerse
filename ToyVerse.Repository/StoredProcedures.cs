namespace ToyVerse.Repository
{
    public static class StoredProcedures
    {
        // -------------------- Roles --------------------
        public const string GetAllRoles = "sp_Roles_GetAll";
        public const string GetRoleById = "sp_Roles_GetById";
        public const string CreateRole = "sp_Roles_Create";
        public const string UpdateRole = "sp_Roles_Update";
        public const string DeleteRole = "sp_Roles_Delete";

        // -------------------- Categories --------------------
        public const string CreateCategory = "sp_Category_Insert";
        public const string UpdateCategory = "sp_Category_Update";
        public const string GetCategoryById = "sp_Category_GetById";
        public const string GetAllCategories = "sp_Category_GetAll";
        public const string DeleteCategory = "sp_Category_Delete";

        // -------------------- ProductFile --------------------
        public const string CreateProductFile = "sp_ProductFile_Insert";


        // -------- Products --------
        public const string CreateProduct = "sp_Product_Insert";
        public const string UpdateProduct = "sp_Product_Update";
        public const string DeleteProduct = "sp_Product_Delete";
        public const string GetProductById = "sp_Product_GetById";
        public const string GetAllProducts = "sp_Product_GetAll";
        public const string GetProductsByCategory = "sp_Product_GetByCategory";

    }
}
