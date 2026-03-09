using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using CapaDatos;
using CD_Empleados;


namespace DT_Negocio
{

    public class cliente : CD_Conexion
    {
        public int id_cliente { get; set; } 
        public string nombre_cliente { get; set; } 
        public string apellido_cliente { get; set; } 
        public string telefono_cliente { get; set; } 
        public string direccion_cliente { get; set; }

        public cliente(string Nombre_cleinte, string Apellido_cliente, string Telefono_cliente, string Dirreccion_cliente)
        {
            nombre_cliente = Nombre_cleinte;
            apellido_cliente = Apellido_cliente;
            telefono_cliente = Telefono_cliente;
            direccion_cliente = Dirreccion_cliente;
        }

    }

     public class empleado : CD_Conexion
    {
        public int id_empleado { get; set; }
        public string nombre_empleado { get; set; }
        public string apellido_empleado { get; set; }
        public string telefono_empleado { get; set; }
        public string direccion_empleado { get; set; }

        public empleado(string Nombre_empleado, string Apellido_empleado, string Telefono_empleado, string Dirreccion_empleado)
        {
            nombre_empleado = Nombre_empleado;
            apellido_empleado = Apellido_empleado;
            telefono_empleado = Telefono_empleado;
            direccion_empleado = Dirreccion_empleado;
            
        }

    }

    public class servicio : CD_Conexion
    {
        public int id_servicio { get; set; }
        public string nombre_servicio { get; set; }
        public string descripcion_servicio { get; set; }
        public decimal precio_servicio { get; set; }

        public servicio (string Nombre_servicio, string Descripcion_servicio, decimal Precio_servicio)
        {
            nombre_servicio = Nombre_servicio;
            descripcion_servicio = Descripcion_servicio;
            precio_servicio = Precio_servicio;
        }
    }

    public class citas : CD_Conexion
    {
        public int id_cita { get; set; }
        public DateTime fecha { get; set; }
        public DateTime hora { get; set; }
        public decimal precio_total {  get; set; }

        public citas (DateTime Fecha, DateTime Hora, decimal Precio_total)
        {
            fecha = Fecha;
            hora = Hora;
            precio_total = Precio_total;

        }



    }



}


