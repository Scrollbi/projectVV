using project2.Models;
using System;
using System.Windows;

namespace project2.Windows
{
    public partial class ProductEditWindow : Window
    {
        private Product _product;
        private DatabaseContext _context;

        public ProductEditWindow(Product product)
        {
            InitializeComponent();
            _context = new DatabaseContext();
            _product = product ?? new Product();
            LoadProductData();
        }

        private void LoadProductData()
        {
            if (_product.Id > 0)
            {
                txtName.Text = _product.Name;
                txtCategory.Text = _product.Category;
                txtManufacturer.Text = _product.Manufacturer;
                txtPrice.Text = _product.Price?.ToString();
                txtDiscount.Text = _product.Discount?.ToString();
                txtStockQuantity.Text = _product.StockQuantity?.ToString();
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (ValidateInput())
            {
                try
                {
                    _product.Name = txtName.Text;
                    _product.Category = txtCategory.Text;
                    _product.Manufacturer = txtManufacturer.Text;
                    _product.Price = decimal.Parse(txtPrice.Text);
                    _product.Discount = string.IsNullOrEmpty(txtDiscount.Text) ? null : decimal.Parse(txtDiscount.Text);
                    _product.StockQuantity = int.Parse(txtStockQuantity.Text);

                    if (_product.Id == 0)
                    {
                        _context.Products.Add(_product);
                    }
                    else
                    {
                        _context.Products.Update(_product);
                    }

                    _context.SaveChanges();
                    DialogResult = true;
                    Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите наименование товара", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Введите корректную цену", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            if (!int.TryParse(txtStockQuantity.Text, out int quantity) || quantity < 0)
            {
                MessageBox.Show("Введите корректное количество", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            if (!string.IsNullOrEmpty(txtDiscount.Text) &&
                (!decimal.TryParse(txtDiscount.Text, out decimal discount) || discount < 0 || discount > 100))
            {
                MessageBox.Show("Введите корректную скидку (0-100%)", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            return true;
        }
    }
}