using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace InventorySystem.Models
{
    public static class Inventory
    //Global headquarters of inhouse and outsourced products
    {
        public static BindingList<Product> Products { get; set; } = new BindingList<Product>();
        public static BindingList<Part> AllParts { get; set; } = new BindingList<Part>();
        public static void addProduct(Product product)
        {
            Products.Add(product);
        }

        public static bool removeProduct(Product product)
        {
            return Products.Remove(product);
        }

        public static Product lookupProduct(int ProductID)
        {

            foreach (Product product in Products)
            {
                if (product.ProductID == ProductID)
                {
                    return product;
                }
            }
            return null;
        }

        public static void updateProduct(int productID, Product updatedProduct)
        {
            for (int i = 0; i < Products.Count; i++)
            {
                if (Products[i].ProductID == productID)
                {
                    Products[i] = updatedProduct;
                    return;
                }
            }
        }

        public static void addPart(Part part)
        {
            AllParts.Add(part);
        }

        public static bool deletePart(Part part)
        {
            return AllParts.Remove(part);
        }

        public static Part lookupPart(int partID)
        {
            foreach (Part part in AllParts)
            {
                if (part.PartID == partID)
                {
                    return part;
                }
            }
            return null;
        }

        public static void updatePart(int partID, Part updatedPart)
        {
            for (int i = 0; i < AllParts.Count; i++)
            {
                if (AllParts[i].PartID == partID)
                {
                    AllParts[i] = updatedPart;
                    return;
                }
            }

        }

        public static bool IsPartAssociatedWithAnyProduct(int partID)
        {
            foreach (Product product in Products)
            {
                if (product.AssociatedParts.Any(Part => Part.PartID == partID))
                {
                    return true;
                }
            }

            return false;
        }

        public static BindingList<Part> SearchParts(string searchString)
        {
            if (string.IsNullOrWhiteSpace(searchString))
            {
                return AllParts;
            }

            string searchTerm = searchString.Trim().ToLower();

            var filteredParts = AllParts
                .Where(p => 
                    p.PartID.ToString().Contains(searchTerm) || 
                    p.Name.ToLower().Contains(searchTerm)
                    
                    )

                    .ToList();

            return new BindingList<Part> (filteredParts);
        }

        public static BindingList<Product> SearchProducts(string searchString)
        {
            if (string.IsNullOrWhiteSpace(searchString))
            {
                return Products;
            }

            string searchTerm = searchString.Trim().ToLower();

            var filteredProducts = Products
                .Where(p =>
                    p.ProductID.ToString().Contains(searchTerm) ||
                    p.Name.ToLower().Contains(searchTerm)

                    )

                    .ToList();

            return new BindingList<Product>(filteredProducts);
        }

    }
}
