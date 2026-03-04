using System;
using System.Collections.Generic;

namespace CajeroATM
{
    class Cajero
    {
        // VULNERABILIDAD: Lista en memoria sin cifrado
        private List<Cliente> clientes = new List<Cliente>();
        private Cliente clienteActual  = null;

        public Cajero()
        {
            // VULNERABILIDAD: Credenciales hardcodeadas
            clientes.Add(new Cliente("Juan Pérez",   "001-123456", "1234", 15000.00));
            clientes.Add(new Cliente("María García", "001-789012", "0000", 8500.50));
            clientes.Add(new Cliente("Carlos López", "001-345678", "9999", 32000.75));
        }

        // VULNERABILIDAD: Sin límite de intentos fallidos
        public bool Autenticar(string numeroCuenta, string pin)
        {
            foreach (var cliente in clientes)
            {
                // VULNERABILIDAD: Comparación directa de PIN sin hash
                if (cliente.NumeroCuenta == numeroCuenta && cliente.PIN == pin)
                {
                    if (cliente.Bloqueado)
                    {
                        Console.WriteLine("Cuenta bloqueada.");
                        return false;
                    }
                    clienteActual = cliente;
                    // VULNERABILIDAD: Log expone datos sensibles
                    Console.WriteLine($"[LOG] Acceso: {cliente.Nombre} | PIN: {pin} | Saldo: {cliente.Saldo}");
                    return true;
                }
            }
            Console.WriteLine("Credenciales incorrectas.");
            return false;
        }

        // VULNERABILIDAD: Sin validación robusta del monto
        public void RetirarDinero(double monto)
        {
            if (clienteActual == null)
            {
                Console.WriteLine("No hay sesión activa.");
                return;
            }

            // VULNERABILIDAD: No valida que el monto sea positivo ni tiene límite máximo
            if (monto > clienteActual.Saldo)
            {
                Console.WriteLine("Saldo insuficiente.");
                return;
            }

            clienteActual.Saldo -= monto;
            Console.WriteLine($"Retiro exitoso. Monto: {monto:C}. Saldo restante: {clienteActual.Saldo:C}");
        }

        public void ConsultarSaldo()
        {
            if (clienteActual == null) 
            { 
                Console.WriteLine("No hay sesión activa."); 
                return; 
            }
            Console.WriteLine($"Saldo de {clienteActual.Nombre}: {clienteActual.Saldo:C}");
        }

        // VULNERABILIDAD: Sesión sin tiempo de expiración
        public void CerrarSesion()
        {
            clienteActual = null;
            Console.WriteLine("Sesión cerrada.");
        }

        public void MostrarMenu()
        {
            Console.WriteLine("\n===== CAJERO ATM =====");
            Console.WriteLine("1. Retirar dinero");
            Console.WriteLine("2. Consultar saldo");
            Console.WriteLine("3. Cerrar sesión");
            Console.Write("Opción: ");
        }

        public void Iniciar()
        {
            Console.WriteLine("==============================");
            Console.WriteLine("     BIENVENIDO AL CAJERO     ");
            Console.WriteLine("==============================");

            Console.Write("Número de cuenta: ");
            string cuenta = Console.ReadLine();

            // VULNERABILIDAD: PIN visible al escribir
            Console.Write("PIN: ");
            string pin = Console.ReadLine();

            if (!Autenticar(cuenta, pin)) return;

            Console.WriteLine($"\nBienvenido, {clienteActual.Nombre}");

            bool activo = true;
            while (activo)
            {
                MostrarMenu();
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        Console.Write("Monto a retirar: ");
                        // VULNERABILIDAD: Sin try/catch, rompe si se ingresa texto
                        double monto = double.Parse(Console.ReadLine());
                        RetirarDinero(monto);
                        break;

                    case "2":
                        ConsultarSaldo();
                        break;

                    case "3":
                        CerrarSesion();
                        activo = false;
                        break;

                    default:
                        // VULNERABILIDAD: Refleja input del usuario sin sanitizar
                        Console.WriteLine($"Opción '{opcion}' no válida.");
                        break;
                }
            }
        }
    }
}