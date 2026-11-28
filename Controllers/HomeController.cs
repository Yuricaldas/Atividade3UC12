using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using LHPet.Models;

namespace LHPet.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        //Criando cliente
        Cliente cliente1 = new Cliente(01, "Agnelo", "123.456.789-00", "agnelo@provedor.br", "Mindinho");
        Cliente cliente2 = new Cliente(02, "Julio Cocorico", "987.654.321-11", "cocorico@provedor.com", "pegazus");
        Cliente cliente3 = new Cliente(03, "bibi", "456.789.123-55", "bibi@provedor.com", "Baby");
        Cliente cliente4 = new Cliente(04, "Telbaldo", "111.222.333-44", "Telbado@provedor.com", "perola");
        Cliente cliente5 = new Cliente(05, "Charlie Harpper", "555.666.777-87", "Charlie@provedor.com", "raika");


        //Criando fornecedores

        Fornecedor fornecedor1 = new Fornecedor(01, "eu PET S/A", "14.182.102.0001-80", "eu@provedor.org");
        Fornecedor fornecedor2 = new Fornecedor(02, "tu Alt Dog", "15.833.3308.0001-70", "tu@provedor.com");
        Fornecedor fornecedor3 = new Fornecedor(03, "nos PET S/A", "44.222.892.8547-90", "nos@provedor.com");
        Fornecedor fornecedor4 = new Fornecedor(04, "vos PET S/A", "44.372.102.0001-80", "vos@provedor.com");
        Fornecedor fornecedor5 = new Fornecedor(05, "eles PET S/A", "54.892.567.7841-99", "eles@provedor.com");


        //Criando Listas
        List<Cliente> listaClientes = new List<Cliente>();
        listaClientes.Add(cliente1);
        listaClientes.Add(cliente2);
        listaClientes.Add(cliente3);
        listaClientes.Add(cliente4);
        listaClientes.Add(cliente5);

        //Criando listas do fornecedor
        List<Fornecedor> listaFornecedores = new List<Fornecedor>();
        listaFornecedores.Add(fornecedor1);
        listaFornecedores.Add(fornecedor2);
        listaFornecedores.Add(fornecedor3);
        listaFornecedores.Add(fornecedor4);
        listaFornecedores.Add(fornecedor5);

        //Enviando para a View
        ViewBag.listaClientes = listaClientes;
        ViewBag.listaFornecedores = listaFornecedores;
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
