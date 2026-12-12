using My_PortA.Model;
using My_PortA.Repository;
using My_PortA.Services;
using My_PortA.View;
using My_PortA.ViewModel;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace My_PortA.Navigation
{
    class NavigationService : INavigationService
    {
        private readonly Frame _mainFrame;
        private readonly Action _showMainMenu;

        private readonly ProductViewModel _productViewModel;
        private readonly SaleViewModel _saleViewModel;

        private readonly IMessage _msg;
        private readonly ISaleRepository _saleRepository;
        private readonly IProductRepository _productRepository;
        private readonly Login _login;

        public NavigationService(Frame mainFrame, Action showMainMenu, ProductViewModel productViewModel, SaleViewModel saleViewModel, IMessage msg, ISaleRepository saleRepository, IProductRepository productRepository, Login login)
        {
            _mainFrame = mainFrame;

            _showMainMenu = showMainMenu;

            _productViewModel = productViewModel;

            _saleViewModel = saleViewModel;

            _msg = msg;

            _saleRepository = saleRepository;

            _productRepository = productRepository;

            _login = login;
        }

        private void NavigateToPage(Page page)
        {
            _mainFrame.Visibility = Visibility.Visible;
            _mainFrame.Navigate(page);
        }

        public void NavigateToMainMenu()
        {
            _mainFrame.Content = null;
            _mainFrame.Visibility = Visibility.Collapsed;

            _showMainMenu();
        }

        public void NavigateToLoginPage()
        {
            // Implementeres afhængigt af din loginstruktur
        }

        public void NavigateToSalePage()
        {
            NavigateToPage(new SalePage(_productViewModel, _msg, _saleRepository, _saleViewModel));
        }

        public void NavigateToAddProductPage()
        {
            NavigateToPage(new AddProductPage(_productViewModel));
        }

        public void NavigateToProductAdministationPage()
        {
            NavigateToPage(new ProductAdministrationPage(_productViewModel));
        }

        public void NavigateToUpdateUserPage()
        {
            
        }

        public void NavigateToUserAdministaionPage()
        {
            if (!_login.IsCurrentUserAdmin())
            {
                _msg.ShowError("Du har ikke adgang til brugeradministration.");
                return;
            }

            NavigateToPage(new UserAdministrationPage());
        }
    }
}

