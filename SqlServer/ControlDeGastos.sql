create table Gastos 
(
	ID_Gasto int identity (1,1) primary key ,
	Descripcion varchar(100) not null,
	Categoria varchar(50) not null,
	Monto decimal(10,2) not null,
	Fecha date not null,
	MetodoPago varchar(30) not null

);
---------------------------------------------------------------------

create or alter procedure sp_AgregarGasto
	@Descripcion varchar(100),
	@Categoria varchar(50), 
	@Monto decimal,
	@Fecha date,
	@MetodoPago varchar(30)
as 
begin 
	insert into Gastos (Descripcion,Categoria,Monto,Fecha,MetodoPago) values (@Descripcion,@Categoria,@Monto,@Fecha,@MetodoPago)

end;

exec sp_AgregarGasto 'Descripion del producto','Categoria generica',5000.00,'2026-11-15','Tarjeta de Credito'

----------------------------------------------------------------------------------------

create or alter procedure sp_ListarGastosDesc
as
begin
	set nocount on 
	select * from Gastos order by Fecha desc
end;


exec sp_ListarGastosDesc

-----------------------------------------------------------------------------------------
create or alter procedure sp_BuscarGasto
	@ID_Gasto int
as 
begin 
	select * from Gastos where ID_Gasto = @ID_Gasto
end;

exec sp_BuscarGasto 3
-----------------------------------------------------------------------------------------
create or alter procedure sp_ActualizarGasto
	@ID_Gasto int,
	@Descripcion varchar(100),
	@Categoria varchar(50),
	@Monto decimal(10,2),
	@Fecha date,
	@MetodoPago varchar(30)
as
begin
	update Gastos
	set Descripcion = @Descripcion, Categoria = @Categoria,
	Monto = @Monto,Fecha = @Fecha,MetodoPago= @MetodoPago
	where ID_Gasto = @ID_Gasto
end;


exec sp_ActualizarGasto 2,'NuevaDescripcionActualizada','CategoriaActulizada',5000.34,'2026/09/12','Tarjeta de Credito'
--------------------------------------------------------------------------------------------
create or alter procedure sp_EliminarGasto
	@ID_Gasto int
as 
begin
	delete from Gastos where ID_Gasto = @ID_Gasto
end

exec sp_EliminarGasto 1

exec sp_ListarGastos

use ControlGastosDB

EXEC sp_AgregarGasto
@Descripcion = 'Compra supermercado',
@Categoria = 'Alimentación',
@Monto = 2500,
@Fecha = '2026-10-05',
@MetodoPago = 'Tarjeta de credito';

EXEC sp_AgregarGasto
@Descripcion = 'Combustible vehículo',
@Categoria = 'Transporte',
@Monto = 3200,
@Fecha = '2026-10-08',
@MetodoPago = 'Efectivo';

EXEC sp_AgregarGasto
@Descripcion = 'Factura electricidad',
@Categoria = 'Servicios',
@Monto = 4500,
@Fecha = '2026-10-10',
@MetodoPago = 'Transferencia';

EXEC sp_AgregarGasto
@Descripcion = 'Servicio de internet',
@Categoria = 'Servicios',
@Monto = 1800,
@Fecha = '2026-10-12',
@MetodoPago = 'Tarjeta de credito';

EXEC sp_AgregarGasto
@Descripcion = 'Consulta médica',
@Categoria = 'Salud',
@Monto = 2500,
@Fecha = '2026-10-15',
@MetodoPago = 'Efectivo';

EXEC sp_AgregarGasto
@Descripcion = 'Compra de medicamentos',
@Categoria = 'Salud',
@Monto = 950,
@Fecha = '2026-10-15',
@MetodoPago = 'Efectivo';

EXEC sp_AgregarGasto
@Descripcion = 'Pago universidad',
@Categoria = 'Educación',
@Monto = 6500,
@Fecha = '2026-10-20',
@MetodoPago = 'Transferencia';

EXEC sp_AgregarGasto
@Descripcion = 'Compra de ropa',
@Categoria = 'Ropa',
@Monto = 3800,
@Fecha = '2026-10-25',
@MetodoPago = 'Tarjeta de credito';

EXEC sp_AgregarGasto
@Descripcion = 'Almuerzo restaurante',
@Categoria = 'Alimentación',
@Monto = 850,
@Fecha = '2026-11-02',
@MetodoPago = 'Efectivo';

EXEC sp_AgregarGasto
@Descripcion = 'Transporte público',
@Categoria = 'Transporte',
@Monto = 300,
@Fecha = '2026-11-04',
@MetodoPago = 'Efectivo';

EXEC sp_AgregarGasto
@Descripcion = 'Compra de accesorios PC',
@Categoria = 'Tecnología',
@Monto = 4200,
@Fecha = '2026-11-07',
@MetodoPago = 'Tarjeta de credito';

EXEC sp_AgregarGasto
@Descripcion = 'Suscripción mensual',
@Categoria = 'Entretenimiento',
@Monto = 750,
@Fecha = '2026-11-10',
@MetodoPago = 'Tarjeta de credito';

EXEC sp_AgregarGasto
@Descripcion = 'Compra de alimentos',
@Categoria = 'Alimentación',
@Monto = 1900,
@Fecha = '2026-11-15',
@MetodoPago = 'Transferencia';

EXEC sp_AgregarGasto
@Descripcion = 'Reparación vehículo',
@Categoria = 'Transporte',
@Monto = 5500,
@Fecha = '2026-11-18',
@MetodoPago = 'Efectivo';

EXEC sp_AgregarGasto
@Descripcion = 'Compra de libros',
@Categoria = 'Educación',
@Monto = 1600,
@Fecha = '2026-11-20',
@MetodoPago = 'Transferencia';

EXEC sp_AgregarGasto
@Descripcion = 'Cena familiar',
@Categoria = 'Alimentación',
@Monto = 2800,
@Fecha = '2026-11-25',
@MetodoPago = 'Tarjeta de credito';

EXEC sp_AgregarGasto
@Descripcion = 'Pago de agua',
@Categoria = 'Servicios',
@Monto = 650,
@Fecha = '2026-12-01',
@MetodoPago = 'Transferencia';

EXEC sp_AgregarGasto
@Descripcion = 'Compra de zapatos',
@Categoria = 'Ropa',
@Monto = 2900,
@Fecha = '2026-12-02',
@MetodoPago = 'Tarjeta de credito';

EXEC sp_AgregarGasto
@Descripcion = 'Combustible',
@Categoria = 'Transporte',
@Monto = 2500,
@Fecha = '2026-12-03',
@MetodoPago = 'Efectivo';

EXEC sp_AgregarGasto
@Descripcion = 'Compra de productos de limpieza',
@Categoria = 'Hogar',
@Monto = 1200,
@Fecha = '2026-12-04',
@MetodoPago = 'Transferencia';
GO



