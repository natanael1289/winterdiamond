using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Migrations;
using VeterinariaAPI.Models;

#nullable disable

namespace VeterinariaAPI.Migrations
{
    /// <inheritdoc />
    public partial class SeedDatosPrueba : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Contraseña demo para todas las cuentas: Demo1234!
            var hash = new PasswordHasher<Usuario>()
                .HashPassword(new Usuario(), "Demo1234!");

            // 1. Cargos
            migrationBuilder.Sql(@"
INSERT INTO cargo (Nombre, Descripcion, Activo) VALUES
('Administrador', 'Acceso completo al sistema', 1),
('Recepcionista', 'Atención al público y gestión de turnos', 1),
('Veterinario', 'Atención clínica de mascotas', 1),
('Auxiliar', 'Apoyo a la atención clínica y tareas generales de la clínica', 1),
('Peluquero', 'Baño, corte y estética de las mascotas', 1),
('Limpieza', 'Higiene y mantenimiento de las instalaciones', 1);
");

            // 2. Empleados
            migrationBuilder.Sql(@"
INSERT INTO empleado (Nombre, Apellido, Documento, Telefono, Mail, Cargo) VALUES
('Admin', 'Demo', 'EMP-0001', '099111111', 'admin.demo@veterinaria.test', 'Administrador'),
('Recepción', 'Demo', 'EMP-0002', '099222222', 'recepcion.demo@veterinaria.test', 'Recepcionista'),
('Luis', 'Fernández', 'EMP-0003', '099333333', 'vet.demo@veterinaria.test', 'Veterinario'),
('Mónica', 'Cabrera', 'EMP-0004', '099611111', 'monica.cabrera@veterinaria.test', 'Auxiliar'),
('Matías', 'Ferreyra', 'EMP-0005', '099622222', 'matias.ferreyra@veterinaria.test', 'Peluquero'),
('Marta', 'Núñez', 'EMP-0006', '099633333', 'marta.nunez@veterinaria.test', 'Limpieza'),
('Nicolás', 'Echeverría', 'EMP-0007', '099644444', 'nicolas.echeverria@veterinaria.test', 'Veterinario');
");

            // 3. Perfil de veterinario
            migrationBuilder.Sql(@"
INSERT INTO veterinario (IdEmpleado, Especialidad, Matricula)
SELECT IdEmpleado, 'Dermatología', 'VET-0001'
FROM empleado
WHERE Documento = 'EMP-0003';

INSERT INTO veterinario (IdEmpleado, Especialidad, Matricula)
SELECT IdEmpleado, 'Cardiología', 'VET-0002'
FROM empleado
WHERE Documento = 'EMP-0007';
");

            // 4. Clientes
            migrationBuilder.Sql(@"
INSERT INTO cliente
    (Nombre, SegundoNombre, Apellido, SegundoApellido, Documento, Telefono, Mail, Direccion, Puntos)
VALUES
('Cliente', NULL, 'Demo', NULL, 'CLI-0001', '098111111', 'cliente.demo@correo.test', 'Av. Italia 1234', 120),
('Lucía', NULL, 'Fernández', NULL, 'CLI-0002', '098222222', 'lucia.fernandez@correo.test', 'Bulevar España 2345', 60),
('Martín', NULL, 'Pereira', NULL, 'CLI-0003', '098333333', 'martin.pereira@correo.test', 'Rivera 3456', 30),
('Valentina', NULL, 'Gómez', NULL, 'CLI-0004', '099444444', 'valentina.gomez@correo.test', '18 de Julio 1450', 45),
('Santiago', NULL, 'Rodríguez', NULL, 'CLI-0005', '099555555', 'santiago.rodriguez@correo.test', 'Colonia 2100', 80),
('Camila', NULL, 'Silva', NULL, 'CLI-0006', '099666666', 'camila.silva@correo.test', 'Maldonado 890', 25),
('Nicolás', NULL, 'Suárez', NULL, 'CLI-0007', '099777777', 'nicolas.suarez@correo.test', 'Rivera 1800', 110),
('Florencia', NULL, 'Castro', NULL, 'CLI-0008', '099888888', 'florencia.castro@correo.test', 'Avenida Brasil 1200', 35),
('Agustín', NULL, 'López', NULL, 'CLI-0009', '099999999', 'agustin.lopez@correo.test', 'Bulevar Artigas 2300', 70),
('Martina', NULL, 'Díaz', NULL, 'CLI-0010', '098444444', 'martina.diaz@correo.test', 'Canelones 1500', 90),
('Federico', NULL, 'Martínez', NULL, 'CLI-0011', '098555555', 'federico.martinez@correo.test', 'Durazno 1700', 15),
('Sofía', NULL, 'Álvarez', NULL, 'CLI-0012', '098666666', 'sofia.alvarez@correo.test', 'Ejido 950', 55),
('Diego', NULL, 'Romero', NULL, 'CLI-0013', '098777777', 'diego.romero@correo.test', 'Paysandú 1100', 40),
('Carolina', NULL, 'Torres', NULL, 'CLI-0014', '098888888', 'carolina.torres@correo.test', 'Mercedes 2000', 100),
('Pablo', NULL, 'Acosta', NULL, 'CLI-0015', '098999999', 'pablo.acosta@correo.test', 'Convención 1300', 20),
('Joaquín', NULL, 'Vidal', NULL, 'CLI-0016', '099123456', 'joaquin.vidal@correo.test', 'Av. Rivera 2890', 50);
");

            // 5. Usuarios (contraseña Demo1234!)
            migrationBuilder.Sql($@"
INSERT INTO usuario (NombreUsuario, PasswordHash, Rol, IdCliente, IdEmpleado, Activo)
SELECT 'admin', '{hash}', 'Administrador', NULL, IdEmpleado, 1
FROM empleado WHERE Documento = 'EMP-0001';

INSERT INTO usuario (NombreUsuario, PasswordHash, Rol, IdCliente, IdEmpleado, Activo)
SELECT 'recepcion', '{hash}', 'Recepcionista', NULL, IdEmpleado, 1
FROM empleado WHERE Documento = 'EMP-0002';

INSERT INTO usuario (NombreUsuario, PasswordHash, Rol, IdCliente, IdEmpleado, Activo)
SELECT 'veterinario', '{hash}', 'Veterinario', NULL, IdEmpleado, 1
FROM empleado WHERE Documento = 'EMP-0003';

INSERT INTO usuario (NombreUsuario, PasswordHash, Rol, IdCliente, IdEmpleado, Activo)
SELECT 'veterinario2', '{hash}', 'Veterinario', NULL, IdEmpleado, 1
FROM empleado WHERE Documento = 'EMP-0007';

INSERT INTO usuario (NombreUsuario, PasswordHash, Rol, IdCliente, IdEmpleado, Activo)
SELECT 'cliente', '{hash}', 'Cliente', IdCliente, NULL, 1
FROM cliente WHERE Documento = 'CLI-0001';

INSERT INTO usuario (NombreUsuario, PasswordHash, Rol, IdCliente, IdEmpleado, Activo)
SELECT
    CONCAT('cliente', SUBSTRING(c.Documento, 5)),
    '{hash}',
    'Cliente',
    c.IdCliente,
    NULL,
    1
FROM cliente c
WHERE c.Documento BETWEEN 'CLI-0002' AND 'CLI-0016';
");

            // 6. Mascotas con imagen
            migrationBuilder.Sql(@"
INSERT INTO mascota
    (Nombre, Especie, Raza, Sexo, FechaNacimiento, Peso, Observaciones, ImageUrl, ImageKey, IdCliente)
SELECT 'Firulais', 'Perro', 'Golden Retriever', 'Macho', '2020-03-15', 28.40,
       'Muy sociable, control anual al día.',
       'https://images.unsplash.com/photo-1552053831-71594a27632d?auto=format&fit=crop&w=400&q=80', '',
       IdCliente
FROM cliente WHERE Documento = 'CLI-0001';

INSERT INTO mascota
    (Nombre, Especie, Raza, Sexo, FechaNacimiento, Peso, Observaciones, ImageUrl, ImageKey, IdCliente)
SELECT 'Michi', 'Gato', 'Siamés', 'Hembra', '2021-07-01', 4.20,
       'Gata tranquila, requiere control dental.',
       'https://images.unsplash.com/photo-1514888286974-6c03e2ca1dba?auto=format&fit=crop&w=400&q=80', '',
       IdCliente
FROM cliente WHERE Documento = 'CLI-0001';

INSERT INTO mascota
    (Nombre, Especie, Raza, Sexo, FechaNacimiento, Peso, Observaciones, ImageUrl, ImageKey, IdCliente)
SELECT 'Luna', 'Perro', 'Labrador', 'Hembra', '2019-11-20', 24.10,
       'Muy activa, responde bien al entrenamiento.',
       'https://images.unsplash.com/photo-1507146426996-ef05306b995a?auto=format&fit=crop&w=400&q=80', '',
       IdCliente
FROM cliente WHERE Documento = 'CLI-0002';

INSERT INTO mascota
    (Nombre, Especie, Raza, Sexo, FechaNacimiento, Peso, Observaciones, ImageUrl, ImageKey, IdCliente)
SELECT 'Rocky', 'Perro', 'Bulldog', 'Macho', '2022-01-10', 18.70,
       'Necesita cuidados especiales por piel sensible.',
       'https://images.unsplash.com/photo-1583511655857-d19b40a7a54e?auto=format&fit=crop&w=400&q=80', '',
       IdCliente
FROM cliente WHERE Documento = 'CLI-0003';
");

            // Mascotas adicionales
            migrationBuilder.Sql(@"
INSERT INTO mascota
(Nombre, Especie, Raza, Sexo, FechaNacimiento, Peso, Observaciones, ImageUrl, ImageKey, IdCliente)
SELECT 'Bruno', 'Perro', 'Pastor Alemán', 'Macho', '2021-04-12', 32.00,
       'Perro activo, necesita controles periódicos.',
       'https://images.unsplash.com/photo-1553882809-a4f57e59501d?auto=format&fit=crop&w=400&q=80',
       '', IdCliente
FROM cliente WHERE Documento = 'CLI-0004';

INSERT INTO mascota
(Nombre, Especie, Raza, Sexo, FechaNacimiento, Peso, Observaciones, ImageUrl, ImageKey, IdCliente)
SELECT 'Nala', 'Gato', 'Persa', 'Hembra', '2022-02-10', 4.50,
       'Gata de interior, control de peso.',
       'https://images.unsplash.com/photo-1573865526739-10659fec78a5?auto=format&fit=crop&w=400&q=80',
       '', IdCliente
FROM cliente WHERE Documento = 'CLI-0005';

INSERT INTO mascota
(Nombre, Especie, Raza, Sexo, FechaNacimiento, Peso, Observaciones, ImageUrl, ImageKey, IdCliente)
SELECT 'Toby', 'Perro', 'Bulldog Francés', 'Macho', '2020-08-15', 8.20,
       'Presenta sensibilidad en la piel.',
       'https://images.unsplash.com/photo-1517849845537-4d257902454a?auto=format&fit=crop&w=400&q=80',
       '', IdCliente
FROM cliente WHERE Documento = 'CLI-0006';

INSERT INTO mascota
(Nombre, Especie, Raza, Sexo, FechaNacimiento, Peso, Observaciones, ImageUrl, ImageKey, IdCliente)
SELECT 'Simba', 'Gato', 'Mestizo', 'Macho', '2023-01-20', 4.10,
       'Gato joven, vacunas al día.',
       'https://images.unsplash.com/photo-1519052537078-e6302a4968d4?auto=format&fit=crop&w=400&q=80',
       '', IdCliente
FROM cliente WHERE Documento = 'CLI-0007';

INSERT INTO mascota
(Nombre, Especie, Raza, Sexo, FechaNacimiento, Peso, Observaciones, ImageUrl, ImageKey, IdCliente)
SELECT 'Mora', 'Perro', 'Labrador', 'Hembra', '2019-06-05', 26.00,
       'Requiere seguimiento de peso.',
       'https://images.unsplash.com/photo-1537151625747-768eb6cf92b2?auto=format&fit=crop&w=400&q=80',
       '', IdCliente
FROM cliente WHERE Documento = 'CLI-0008';

INSERT INTO mascota
(Nombre, Especie, Raza, Sexo, FechaNacimiento, Peso, Observaciones, ImageUrl, ImageKey, IdCliente)
SELECT 'Coco', 'Perro', 'Bulldog', 'Macho', '2022-09-11', 3.10,
       'Mascota pequeña, control general.',
       'https://images.unsplash.com/photo-1583337130417-3346a1be7dee?auto=format&fit=crop&w=400&q=80',
       '', IdCliente
FROM cliente WHERE Documento = 'CLI-0009';

INSERT INTO mascota
(Nombre, Especie, Raza, Sexo, FechaNacimiento, Peso, Observaciones, ImageUrl, ImageKey, IdCliente)
SELECT 'Oliver', 'Gato', 'Jaspeado', 'Macho', '2021-12-03', 5.20,
       'Necesita control dental.',
       'https://images.unsplash.com/photo-1533738363-b7f9aef128ce?auto=format&fit=crop&w=400&q=80',
       '', IdCliente
FROM cliente WHERE Documento = 'CLI-0010';

INSERT INTO mascota
(Nombre, Especie, Raza, Sexo, FechaNacimiento, Peso, Observaciones, ImageUrl, ImageKey, IdCliente)
SELECT 'Nina', 'Perro', 'Husky', 'Hembra', '2020-05-17', 12.00,
       'Muy sociable, control anual.',
       'https://images.unsplash.com/photo-1505628346881-b72b27e84530?auto=format&fit=crop&w=400&q=80',
       '', IdCliente
FROM cliente WHERE Documento = 'CLI-0011';

INSERT INTO mascota
(Nombre, Especie, Raza, Sexo, FechaNacimiento, Peso, Observaciones, ImageUrl, ImageKey, IdCliente)
SELECT 'Salem', 'Gato', 'Negro', 'Macho', '2022-11-08', 4.80,
       'Gato de interior, buen estado general.',
       'https://images.unsplash.com/photo-1574158622682-e40e69881006?auto=format&fit=crop&w=400&q=80',
       '', IdCliente
FROM cliente WHERE Documento = 'CLI-0012';

INSERT INTO mascota
(Nombre, Especie, Raza, Sexo, FechaNacimiento, Peso, Observaciones, ImageUrl, ImageKey, IdCliente)
SELECT 'Max', 'Perro', 'Beagle', 'Macho', '2018-10-22', 29.00,
       'Control de articulaciones.',
       'https://images.unsplash.com/photo-1543466835-00a7907e9de1?auto=format&fit=crop&w=400&q=80',
       '', IdCliente
FROM cliente WHERE Documento = 'CLI-0013';

INSERT INTO mascota
(Nombre, Especie, Raza, Sexo, FechaNacimiento, Peso, Observaciones, ImageUrl, ImageKey, IdCliente)
SELECT 'Kira', 'Perro', 'Border Collie', 'Hembra', '2021-03-09', 19.00,
       'Muy activa, necesita ejercicio diario.',
       'https://images.unsplash.com/photo-1503256207526-0d5d80fa2f47?auto=format&fit=crop&w=400&q=80',
       '', IdCliente
FROM cliente WHERE Documento = 'CLI-0014';

INSERT INTO mascota
(Nombre, Especie, Raza, Sexo, FechaNacimiento, Peso, Observaciones, ImageUrl, ImageKey, IdCliente)
SELECT 'Milo', 'Gato', 'Siamés', 'Macho', '2023-07-14', 3.90,
       'Control preventivo.',
       'https://images.unsplash.com/photo-1513360371669-4adf3dd7dff8?auto=format&fit=crop&w=400&q=80',
       '', IdCliente
FROM cliente WHERE Documento = 'CLI-0015';

INSERT INTO mascota
(Nombre, Especie, Raza, Sexo, FechaNacimiento, Peso, Observaciones, ImageUrl, ImageKey, IdCliente)
SELECT 'Pelusa', 'Gato', 'Mestizo', 'Hembra', '2020-06-13', 4.00,
       'Gata tranquila, control anual.',
       'https://images.unsplash.com/photo-1514888286974-6c03e2ca1dba?auto=format&fit=crop&w=400&q=80',
       '', IdCliente
FROM cliente WHERE Documento = 'CLI-0002';

INSERT INTO mascota
(Nombre, Especie, Raza, Sexo, FechaNacimiento, Peso, Observaciones, ImageUrl, ImageKey, IdCliente)
SELECT 'Rocco', 'Perro', 'Bulldog Francés', 'Macho', '2021-08-30', 13.00,
       'Control respiratorio preventivo.',
       'https://images.unsplash.com/photo-1583337130417-3346a1be7dee?auto=format&fit=crop&w=400&q=80',
       '', IdCliente
FROM cliente WHERE Documento = 'CLI-0003';

INSERT INTO mascota
(Nombre, Especie, Raza, Sexo, FechaNacimiento, Peso, Observaciones, ImageUrl, ImageKey, IdCliente)
SELECT 'Mía', 'Gato', 'Atigrado', 'Hembra', '2022-04-18', 4.30,
       'Control general y vacunación.',
       'https://images.unsplash.com/photo-1495360010541-f48722b34f7d?q=80&w=436&auto=format&fit=crop&ixlib=rb-4.1.0&ixid=NHwxMjA3fDA%3D',
       '', IdCliente
FROM cliente WHERE Documento = 'CLI-0003';

INSERT INTO mascota
(Nombre, Especie, Raza, Sexo, FechaNacimiento, Peso, Observaciones, ImageUrl, ImageKey, IdCliente)
SELECT 'Trufa', 'Perro', 'Cocker Spaniel', 'Hembra', '2021-09-05', 13.50,
       'Muy cariñosa, requiere cepillado frecuente.',
       'https://images.unsplash.com/photo-1779561385470-ff5451b6dd94?q=80&w=387&auto=format&fit=crop&ixlib=rb-4.1.0&ixid=NHwxMjA3fDA%3D',
       '', IdCliente
FROM cliente WHERE Documento = 'CLI-0016';
");

            // 7. Categorías de productos
            migrationBuilder.Sql(@"
INSERT INTO categoriaproducto (Nombre, Descripcion) VALUES
('Alimentos', 'Alimentos balanceados y dietas especiales para perros y gatos.'),
('Juguetes', 'Juguetes y entretenimiento para mascotas.'),
('Farmacia', 'Medicamentos, antiparasitarios y suplementos.'),
('Higiene', 'Productos de higiene y cuidado diario.'),
('Accesorios', 'Collares, correas, camas y comederos.');
");

            // 8. Proveedores
            migrationBuilder.Sql(@"
INSERT INTO proveedor (Nombre, Telefono, Mail, Direccion) VALUES
('Nutrición Animal del Sur', '24023344', 'ventas@nutricionalsur.example', 'Av. Italia 2450'),
('Importadora Mascotas Uruguay', '29087766', 'pedidos@impmascotas.example', 'Camino Carrasco 4100'),
('Farmacia Veterinaria Central', '24115599', 'ventas@farmaciavet.example', 'Colonia 1234');
");

            // 9. Productos
            migrationBuilder.Sql(@"
INSERT INTO producto
    (Nombre, Descripcion, CostoCompra, PrecioVenta, Stock, StockMinimo,
     DiasEntregaProveedor, ImageUrl, ImageKey, IdCategoria)
SELECT t.Nombre, t.Descripcion, t.CostoCompra, t.PrecioVenta,
       t.Stock, t.StockMinimo, t.DiasEntregaProveedor,
       t.ImageUrl, t.ImageKey, c.IdCategoria
FROM (
    SELECT 'Alimento Canino Adulto 15 kg' AS Nombre,
           'Alimento balanceado premium para perros adultos.' AS Descripcion,
           1450.00 AS CostoCompra, 2190.00 AS PrecioVenta, 15 AS Stock,
           8 AS StockMinimo, 4 AS DiasEntregaProveedor,
           'https://zooutlet.hu/UserFiles/Product/5900951019845-1662023558.jpg' AS ImageUrl,
           '' AS ImageKey, 'Alimentos' AS Categoria
    UNION ALL SELECT 'Alimento Canino Cachorro 10 kg',
           'Fórmula para cachorros con proteínas de alta calidad.',
           1180.00, 1790.00, 22, 6, 4,
           'https://www.discountpetcare.com.au/images/ProductImagesNew/Optimum-puppy-3kg_11072024_004001.jpg',
           '', 'Alimentos'
    UNION ALL SELECT 'Alimento Gato Adulto 10 kg',
           'Alimento completo para gatos adultos.',
           1290.00, 1950.00, 6, 5, 5,
           'https://www.petheaven.co.za/media/catalog/product/cache/1/image/600x/040ec09b1e35df139433887a97daa66f/l/c/lc_feline_adult_3kg.jpg',
           '', 'Alimentos'
    UNION ALL SELECT 'Alimento Gato Esterilizado 7 kg',
           'Control de peso para gatos esterilizados.',
           1120.00, 1690.00, 3, 4, 5,
           'https://petcom.shop/storage/photos/1/a%20dry%20cat/WhatsApp%20Image%202025-06-06%20at%208.20.33%20AM.jpeg',
           '', 'Alimentos'
    UNION ALL SELECT 'Alimento Húmedo Lata 400 g',
           'Alimento húmedo sabor pollo y arroz.',
           95.00, 160.00, 48, 12, 3,
           'https://cdn.shopify.com/s/files/1/0435/0466/4732/files/UNTAMED_TIN_WILD_TUNA_WITH_SALMON_IN_JELLY_NO_SHADOW_1.png?v=1741174890',
           '', 'Alimentos'
    UNION ALL SELECT 'Alimento Medicado Renal 2 kg',
           'Dieta veterinaria para gatos con problemas renales.',
           980.00, 1490.00, 6, 3, 7,
           'https://cdn.royalcanin-weshare-online.io/EucZr4EBaPOZra8qSd_7/v5/amended-rc-vet-dry-catrenal-eretailkit-b1-page-1-en-gb',
           '', 'Alimentos'

    UNION ALL SELECT 'Pelota de Goma con Sonido',
           'Pelota resistente con sonido para perros.',
           120.00, 260.00, 18, 5, 3,
           'https://media-www.canadiantire.ca/product/living/pet-care/pet-accessories/0427437/pup-treads-ball-with-rope-41e435d5-d8a6-479c-982e-1f5f85feb85c.png',
           '', 'Juguetes'
    UNION ALL SELECT 'Cuerda Trenzada para Perro',
           'Cuerda de algodón para juego y mordida.',
           85.00, 190.00, 7, 4, 3,
           'https://image.chewy.com/is/image/catalog/80734_MAIN._AC_SS1800_V1633021052_.jpg',
           '', 'Juguetes'
    UNION ALL SELECT 'Ratón de Peluche para Gato',
           'Juguete suave con cascabel para gatos.',
           60.00, 150.00, 25, 6, 3,
           'https://animax.ro/cdn/shop/products/jucarie-soricel-trixie-5cm_1200x1200.png?v=1665709265',
           '', 'Juguetes'
    UNION ALL SELECT 'Kong Clásico Mediano',
           'Juguete rellenable de caucho natural.',
           420.00, 790.00, 4, 3, 5,
           'https://cdn11.bigcommerce.com/s-k3kxaf4rop/images/stencil/2560w/products/2003/17432/b1af88d2-ac44-48bf-8be1-51e283088a40_medium__71810.1774033951.386.513.jpg?c=1',
           '', 'Juguetes'

    UNION ALL SELECT 'Antipulgas Pipeta 10-20 kg',
           'Pipeta antipulgas para perros de 10 a 20 kg.',
           340.00, 590.00, 14, 6, 4,
           'https://petsland-egy.com/cdn/shop/files/4234_FiprolentSpotOnKillsFleas_TicksForDogsX1Pipette.jpg?v=1734260914',
           '', 'Farmacia'
    UNION ALL SELECT 'Desparasitante Oral 10 kg',
           'Comprimidos desparasitantes de amplio espectro.',
           280.00, 480.00, 10, 4, 5,
           'https://silkwormshop.co.za/wp-content/uploads/2023/11/Triworm-D-Dewormer-Dog-600x600.webp',
           '', 'Farmacia'
    UNION ALL SELECT 'Vitaminas Articulares 60 u',
           'Suplemento para articulaciones y movilidad.',
           420.00, 750.00, 5, 4, 6,
           'https://www.vitabiotics.com/cdn/shop/products/Joints_and_Bones_707c27a8-5f3b-4731-8d4d-8da3d5ad0fa8.png?v=1694603050',
           '', 'Farmacia'
    UNION ALL SELECT 'Suplemento Calcio 250 ml',
           'Calcio y fósforo para huesos fuertes.',
           260.00, 480.00, 8, 3, 6,
           'https://almacenspeedway.com/cdn/shop/files/D_Q_NP_2X_782356-MCO84015234098_052025-B.webp?v=1750626360',
           '', 'Farmacia'
    UNION ALL SELECT 'Gotas Óticas 20 ml',
           'Solución para limpieza y cuidado del oído.',
           190.00, 340.00, 12, 4, 4,
           'https://cdn11.bigcommerce.com/s-4l51jzs8vn/images/stencil/1280x1280/products/27066/48557/2270-2__17771.1740695454.jpg?c=1',
           '', 'Farmacia'

    UNION ALL SELECT 'Shampoo Hipoalergénico 500 ml',
           'Shampoo suave para pieles sensibles.',
           180.00, 350.00, 8, 4, 4,
           'https://www.kohepets.com.sg/cdn/shop/products/kin-kind-oatmeal-unscented-sensitive-pet-natural-dog-cat-shampoo.jpg?v=1671432108',
           '', 'Higiene'
    UNION ALL SELECT 'Jabón Antipulgas 250 ml',
           'Jabón medicado contra pulgas y garrapatas.',
           210.00, 390.00, 11, 4, 4,
           'https://zestypaws.com/cdn/shop/files/810030594901_ZP_Dog_FleaAndTickShampoo_16oz_Label_02-P9B-30833_v1_Front.png?v=1774963639&width=1920',
           '', 'Higiene'
    UNION ALL SELECT 'Arena Sanitaria 10 kg',
           'Arena aglomerante con control de olores.',
           320.00, 540.00, 20, 8, 3,
           'https://southernagriculture.com/cdn/shop/products/shopifyjess8_7.png?v=1642803922',
           '', 'Higiene'
    UNION ALL SELECT 'Toallitas Húmedas 80 u',
           'Toallitas de limpieza para mascotas.',
           95.00, 190.00, 16, 6, 3,
           'https://pawschile.com/cdn/shop/files/PET_WIPES_2.jpg?v=1761581034',
           '', 'Higiene'

    UNION ALL SELECT 'Collar Ajustable',
           'Collar de nylon con hebilla metálica.',
           130.00, 290.00, 4, 3, 5,
           'https://assets.petco.com/petco/image/upload/f_auto%2Cq_auto/4688607-center-3',
           '', 'Accesorios'
    UNION ALL SELECT 'Correa Retráctil 5 m',
           'Correa retráctil con freno y mango ergonómico.',
           380.00, 690.00, 6, 3, 5,
           'https://www.cardys.co.uk/cdn/shop/products/mainorange_800x.jpg?v=1674054477',
           '', 'Accesorios'
    UNION ALL SELECT 'Cama Acolchada Mediana',
           'Cama acolchada lavable para perros medianos.',
           850.00, 1490.00, 2, 2, 7,
           'https://www.knuffelwuff.de/media/image/product/9879/lg/knuffelwuff-hundekissen-gatsby-aus-oxford-gewebe~2.jpg',
           '', 'Accesorios'
    UNION ALL SELECT 'Comedero Doble Acero',
           'Comedero doble de acero inoxidable.',
           260.00, 490.00, 9, 3, 4,
           'https://s7d2.scene7.com/is/image/PetSmart/5309770?%24sclp-prd-main_large%24=&fmt=webp&qlt=80',
           '', 'Accesorios'
) t
JOIN categoriaproducto c ON c.Nombre = t.Categoria;
");

            // 10. Catálogo de servicios
            migrationBuilder.Sql(@"
INSERT INTO servicio (Nombre, Descripcion, Precio) VALUES
('Baño y peluquería', 'Baño, secado y corte de pelo adaptado a cada mascota.', 900.00),
('Corte de uñas', 'Corte y limado de uñas con control del estado de las almohadillas.', 350.00),
('Limpieza dental', 'Limpieza bucal preventiva realizada por personal capacitado.', 1200.00),
('Esquila', 'Corte de pelo corto para mascotas que lo necesitan.', 1000.00),
('Baño sanitario', 'Baño especial para la higiene y cuidado del pelaje.', 1100.00),
('Cepillado', 'Cepillado profundo para eliminar pelo muerto y nudos.', 500.00),
('Limpieza de oídos', 'Higiene externa de los oídos de la mascota.', 400.00);
");

            // 11. Tipos de consulta
            migrationBuilder.Sql(@"
INSERT INTO tipoconsulta (Nombre, Descripcion, Precio) VALUES
('Consulta general', 'Evaluación clínica general y control de rutina.', 800.00),
('Control', 'Seguimiento de un tratamiento o patología previa.', 600.00),
('Emergencia', 'Atención prioritaria fuera del horario programado.', 1500.00);
");

            var hoy = DateTime.Today;

            // 12. Turnos de consulta (uno pasado y dos futuros)
            migrationBuilder.Sql($@"
INSERT INTO turno (Fecha, Hora, Estado, TipoTurno, Motivo, IdMascota, IdServicio, IdVeterinario)
SELECT '{F(hoy, -7)}', '09:00:00', 'Realizado', 'Consulta', 'Revisión general',
       m.IdMascota, NULL,
       (SELECT v.IdEmpleado FROM veterinario v
        JOIN empleado e ON e.IdEmpleado = v.IdEmpleado
        WHERE e.Documento = 'EMP-0003')
FROM mascota m WHERE m.Nombre = 'Michi';

INSERT INTO turno (Fecha, Hora, Estado, TipoTurno, Motivo, IdMascota, IdServicio, IdVeterinario)
SELECT '{F(hoy, 3)}', '10:00:00', 'Pendiente', 'Consulta', 'Control anual',
       m.IdMascota, NULL,
       (SELECT v.IdEmpleado FROM veterinario v
        JOIN empleado e ON e.IdEmpleado = v.IdEmpleado
        WHERE e.Documento = 'EMP-0003')
FROM mascota m WHERE m.Nombre = 'Firulais';

INSERT INTO turno (Fecha, Hora, Estado, TipoTurno, Motivo, IdMascota, IdServicio, IdVeterinario)
SELECT '{F(hoy, 1)}', '11:30:00', 'Confirmado', 'Consulta', 'Control anual',
       m.IdMascota, NULL,
       (SELECT v.IdEmpleado FROM veterinario v
        JOIN empleado e ON e.IdEmpleado = v.IdEmpleado
        WHERE e.Documento = 'EMP-0003')
FROM mascota m WHERE m.Nombre = 'Luna';

INSERT INTO turno (Fecha, Hora, Estado, TipoTurno, Motivo, IdMascota, IdServicio, IdVeterinario)
SELECT '{F(hoy, -14)}', '10:30:00', 'Realizado', 'Consulta', 'Chequeo dermatológico',
       m.IdMascota, NULL,
       (SELECT v.IdEmpleado FROM veterinario v
        JOIN empleado e ON e.IdEmpleado = v.IdEmpleado
        WHERE e.Documento = 'EMP-0003')
FROM mascota m WHERE m.Nombre = 'Bruno';

INSERT INTO turno (Fecha, Hora, Estado, TipoTurno, Motivo, IdMascota, IdServicio, IdVeterinario)
SELECT '{F(hoy, -10)}', '09:30:00', 'Cancelado', 'Consulta', 'Control de peso',
       m.IdMascota, NULL,
       (SELECT v.IdEmpleado FROM veterinario v
        JOIN empleado e ON e.IdEmpleado = v.IdEmpleado
        WHERE e.Documento = 'EMP-0003')
FROM mascota m WHERE m.Nombre = 'Nala';

INSERT INTO turno (Fecha, Hora, Estado, TipoTurno, Motivo, IdMascota, IdServicio, IdVeterinario)
SELECT '{F(hoy, 4)}', '09:00:00', 'Pendiente', 'Consulta', 'Revisión general',
       m.IdMascota, NULL,
       (SELECT v.IdEmpleado FROM veterinario v
        JOIN empleado e ON e.IdEmpleado = v.IdEmpleado
        WHERE e.Documento = 'EMP-0003')
FROM mascota m WHERE m.Nombre = 'Toby';

INSERT INTO turno (Fecha, Hora, Estado, TipoTurno, Motivo, IdMascota, IdServicio, IdVeterinario)
SELECT '{F(hoy, 6)}', '10:30:00', 'Confirmado', 'Consulta', 'Control anual',
       m.IdMascota, NULL,
       (SELECT v.IdEmpleado FROM veterinario v
        JOIN empleado e ON e.IdEmpleado = v.IdEmpleado
        WHERE e.Documento = 'EMP-0003')
FROM mascota m WHERE m.Nombre = 'Simba';

INSERT INTO turno (Fecha, Hora, Estado, TipoTurno, Motivo, IdMascota, IdServicio, IdVeterinario)
SELECT '{F(hoy, 8)}', '11:00:00', 'Pendiente', 'Consulta', 'Consulta dermatológica',
       m.IdMascota, NULL,
       (SELECT v.IdEmpleado FROM veterinario v
        JOIN empleado e ON e.IdEmpleado = v.IdEmpleado
        WHERE e.Documento = 'EMP-0003')
FROM mascota m WHERE m.Nombre = 'Mora';

INSERT INTO turno (Fecha, Hora, Estado, TipoTurno, Motivo, IdMascota, IdServicio, IdVeterinario)
SELECT '{F(hoy, 10)}', '14:00:00', 'Confirmado', 'Consulta', 'Control de peso',
       m.IdMascota, NULL,
       (SELECT v.IdEmpleado FROM veterinario v
        JOIN empleado e ON e.IdEmpleado = v.IdEmpleado
        WHERE e.Documento = 'EMP-0003')
FROM mascota m WHERE m.Nombre = 'Coco';

INSERT INTO turno (Fecha, Hora, Estado, TipoTurno, Motivo, IdMascota, IdServicio, IdVeterinario)
SELECT '{F(hoy, -20)}', '09:00:00', 'Realizado', 'Consulta', 'Control general',
       m.IdMascota, NULL,
       (SELECT v.IdEmpleado FROM veterinario v
        JOIN empleado e ON e.IdEmpleado = v.IdEmpleado
        WHERE e.Documento = 'EMP-0003')
FROM mascota m WHERE m.Nombre = 'Nina';

INSERT INTO turno (Fecha, Hora, Estado, TipoTurno, Motivo, IdMascota, IdServicio, IdVeterinario)
SELECT '{F(hoy, -16)}', '10:00:00', 'Realizado', 'Consulta', 'Revisión dermatológica',
       m.IdMascota, NULL,
       (SELECT v.IdEmpleado FROM veterinario v
        JOIN empleado e ON e.IdEmpleado = v.IdEmpleado
        WHERE e.Documento = 'EMP-0003')
FROM mascota m WHERE m.Nombre = 'Salem';

INSERT INTO turno (Fecha, Hora, Estado, TipoTurno, Motivo, IdMascota, IdServicio, IdVeterinario)
SELECT '{F(hoy, -12)}', '11:00:00', 'Realizado', 'Consulta', 'Control de articulaciones',
       m.IdMascota, NULL,
       (SELECT v.IdEmpleado FROM veterinario v
        JOIN empleado e ON e.IdEmpleado = v.IdEmpleado
        WHERE e.Documento = 'EMP-0003')
FROM mascota m WHERE m.Nombre = 'Max';

INSERT INTO turno (Fecha, Hora, Estado, TipoTurno, Motivo, IdMascota, IdServicio, IdVeterinario)
SELECT '{F(hoy, -8)}', '09:30:00', 'Realizado', 'Consulta', 'Chequeo general',
       m.IdMascota, NULL,
       (SELECT v.IdEmpleado FROM veterinario v
        JOIN empleado e ON e.IdEmpleado = v.IdEmpleado
        WHERE e.Documento = 'EMP-0003')
FROM mascota m WHERE m.Nombre = 'Kira';

INSERT INTO turno (Fecha, Hora, Estado, TipoTurno, Motivo, IdMascota, IdServicio, IdVeterinario)
SELECT '{F(hoy, -4)}', '10:00:00', 'Realizado', 'Consulta', 'Control de peso',
       m.IdMascota, NULL,
       (SELECT v.IdEmpleado FROM veterinario v
        JOIN empleado e ON e.IdEmpleado = v.IdEmpleado
        WHERE e.Documento = 'EMP-0003')
FROM mascota m WHERE m.Nombre = 'Milo';

INSERT INTO turno (Fecha, Hora, Estado, TipoTurno, Motivo, IdMascota, IdServicio, IdVeterinario)
SELECT '{F(hoy, -1)}', '15:00:00', 'Realizado', 'Consulta', 'Revisión general',
       m.IdMascota, NULL,
       (SELECT v.IdEmpleado FROM veterinario v
        JOIN empleado e ON e.IdEmpleado = v.IdEmpleado
        WHERE e.Documento = 'EMP-0003')
FROM mascota m WHERE m.Nombre = 'Pelusa';

INSERT INTO turno (Fecha, Hora, Estado, TipoTurno, Motivo, IdMascota, IdServicio, IdVeterinario)
SELECT '{F(hoy, 11)}', '09:30:00', 'Pendiente', 'Consulta', 'Control anual',
       m.IdMascota, NULL,
       (SELECT v.IdEmpleado FROM veterinario v
        JOIN empleado e ON e.IdEmpleado = v.IdEmpleado
        WHERE e.Documento = 'EMP-0003')
FROM mascota m WHERE m.Nombre = 'Rocco';

INSERT INTO turno (Fecha, Hora, Estado, TipoTurno, Motivo, IdMascota, IdServicio, IdVeterinario)
SELECT '{F(hoy, 12)}', '10:30:00', 'Confirmado', 'Consulta', 'Vacunación',
       m.IdMascota, NULL,
       (SELECT v.IdEmpleado FROM veterinario v
        JOIN empleado e ON e.IdEmpleado = v.IdEmpleado
        WHERE e.Documento = 'EMP-0003')
FROM mascota m WHERE m.Nombre = 'Mía';

INSERT INTO turno (Fecha, Hora, Estado, TipoTurno, Motivo, IdMascota, IdServicio, IdVeterinario)
SELECT '{F(hoy, -6)}', '09:00:00', 'Realizado', 'Consulta', 'Control general',
       m.IdMascota, NULL,
       (SELECT v.IdEmpleado FROM veterinario v
        JOIN empleado e ON e.IdEmpleado = v.IdEmpleado
        WHERE e.Documento = 'EMP-0003')
FROM mascota m WHERE m.Nombre = 'Trufa';
");

            // 13. Turnos de servicio (uno pasado y dos futuros)
            migrationBuilder.Sql($@"
INSERT INTO turno (Fecha, Hora, Estado, TipoTurno, Motivo, IdMascota, IdServicio, IdVeterinario)
SELECT '{F(hoy, -3)}', '16:00:00', 'Realizado', 'Servicio', 'Mantenimiento de uñas',
       m.IdMascota,
       (SELECT IdServicio FROM servicio WHERE Nombre = 'Corte de uñas'),
       NULL
FROM mascota m WHERE m.Nombre = 'Michi';

INSERT INTO turno (Fecha, Hora, Estado, TipoTurno, Motivo, IdMascota, IdServicio, IdVeterinario)
SELECT '{F(hoy, 2)}', '15:00:00', 'Pendiente', 'Servicio', 'Baño completo',
       m.IdMascota,
       (SELECT IdServicio FROM servicio WHERE Nombre = 'Baño y peluquería'),
       NULL
FROM mascota m WHERE m.Nombre = 'Rocky';

INSERT INTO turno (Fecha, Hora, Estado, TipoTurno, Motivo, IdMascota, IdServicio, IdVeterinario)
SELECT '{F(hoy, 5)}', '12:00:00', 'Confirmado', 'Servicio', 'Limpieza dental preventiva',
       m.IdMascota,
       (SELECT IdServicio FROM servicio WHERE Nombre = 'Limpieza dental'),
       NULL
FROM mascota m WHERE m.Nombre = 'Luna';

INSERT INTO turno (Fecha, Hora, Estado, TipoTurno, Motivo, IdMascota, IdServicio, IdVeterinario)
SELECT '{F(hoy, -5)}', '10:00:00', 'Realizado', 'Servicio', 'Cepillado completo',
       m.IdMascota,
       (SELECT IdServicio FROM servicio WHERE Nombre = 'Cepillado'),
       NULL
FROM mascota m WHERE m.Nombre = 'Nala';

INSERT INTO turno (Fecha, Hora, Estado, TipoTurno, Motivo, IdMascota, IdServicio, IdVeterinario)
SELECT '{F(hoy, -2)}', '17:00:00', 'Cancelado', 'Servicio', 'Baño sanitario',
       m.IdMascota,
       (SELECT IdServicio FROM servicio WHERE Nombre = 'Baño sanitario'),
       NULL
FROM mascota m WHERE m.Nombre = 'Toby';

INSERT INTO turno (Fecha, Hora, Estado, TipoTurno, Motivo, IdMascota, IdServicio, IdVeterinario)
SELECT '{F(hoy, 3)}', '16:30:00', 'Pendiente', 'Servicio', 'Esquila',
       m.IdMascota,
       (SELECT IdServicio FROM servicio WHERE Nombre = 'Esquila'),
       NULL
FROM mascota m WHERE m.Nombre = 'Bruno';

INSERT INTO turno (Fecha, Hora, Estado, TipoTurno, Motivo, IdMascota, IdServicio, IdVeterinario)
SELECT '{F(hoy, 4)}', '15:30:00', 'Confirmado', 'Servicio', 'Limpieza de oídos',
       m.IdMascota,
       (SELECT IdServicio FROM servicio WHERE Nombre = 'Limpieza de oídos'),
       NULL
FROM mascota m WHERE m.Nombre = 'Simba';

INSERT INTO turno (Fecha, Hora, Estado, TipoTurno, Motivo, IdMascota, IdServicio, IdVeterinario)
SELECT '{F(hoy, 7)}', '10:00:00', 'Pendiente', 'Servicio', 'Baño y peluquería',
       m.IdMascota,
       (SELECT IdServicio FROM servicio WHERE Nombre = 'Baño y peluquería'),
       NULL
FROM mascota m WHERE m.Nombre = 'Mora';

INSERT INTO turno (Fecha, Hora, Estado, TipoTurno, Motivo, IdMascota, IdServicio, IdVeterinario)
SELECT '{F(hoy, 9)}', '13:00:00', 'Confirmado', 'Servicio', 'Corte de uñas',
       m.IdMascota,
       (SELECT IdServicio FROM servicio WHERE Nombre = 'Corte de uñas'),
       NULL
FROM mascota m WHERE m.Nombre = 'Oliver';

INSERT INTO turno (Fecha, Hora, Estado, TipoTurno, Motivo, IdMascota, IdServicio, IdVeterinario)
SELECT '{F(hoy, -20)}', '16:00:00', 'Realizado', 'Servicio', 'Baño y peluquería',
       m.IdMascota,
       (SELECT IdServicio FROM servicio WHERE Nombre = 'Baño y peluquería'),
       NULL
FROM mascota m WHERE m.Nombre = 'Nina';

INSERT INTO turno (Fecha, Hora, Estado, TipoTurno, Motivo, IdMascota, IdServicio, IdVeterinario)
SELECT '{F(hoy, -16)}', '15:00:00', 'Realizado', 'Servicio', 'Cepillado',
       m.IdMascota,
       (SELECT IdServicio FROM servicio WHERE Nombre = 'Cepillado'),
       NULL
FROM mascota m WHERE m.Nombre = 'Salem';

INSERT INTO turno (Fecha, Hora, Estado, TipoTurno, Motivo, IdMascota, IdServicio, IdVeterinario)
SELECT '{F(hoy, -12)}', '16:30:00', 'Realizado', 'Servicio', 'Esquila',
       m.IdMascota,
       (SELECT IdServicio FROM servicio WHERE Nombre = 'Esquila'),
       NULL
FROM mascota m WHERE m.Nombre = 'Max';

INSERT INTO turno (Fecha, Hora, Estado, TipoTurno, Motivo, IdMascota, IdServicio, IdVeterinario)
SELECT '{F(hoy, -8)}', '15:30:00', 'Realizado', 'Servicio', 'Limpieza de oídos',
       m.IdMascota,
       (SELECT IdServicio FROM servicio WHERE Nombre = 'Limpieza de oídos'),
       NULL
FROM mascota m WHERE m.Nombre = 'Kira';

INSERT INTO turno (Fecha, Hora, Estado, TipoTurno, Motivo, IdMascota, IdServicio, IdVeterinario)
SELECT '{F(hoy, -4)}', '16:00:00', 'Realizado', 'Servicio', 'Baño sanitario',
       m.IdMascota,
       (SELECT IdServicio FROM servicio WHERE Nombre = 'Baño sanitario'),
       NULL
FROM mascota m WHERE m.Nombre = 'Milo';

INSERT INTO turno (Fecha, Hora, Estado, TipoTurno, Motivo, IdMascota, IdServicio, IdVeterinario)
SELECT '{F(hoy, -1)}', '17:30:00', 'Realizado', 'Servicio', 'Corte de uñas',
       m.IdMascota,
       (SELECT IdServicio FROM servicio WHERE Nombre = 'Corte de uñas'),
       NULL
FROM mascota m WHERE m.Nombre = 'Pelusa';

INSERT INTO turno (Fecha, Hora, Estado, TipoTurno, Motivo, IdMascota, IdServicio, IdVeterinario)
SELECT '{F(hoy, 11)}', '15:00:00', 'Pendiente', 'Servicio', 'Limpieza dental',
       m.IdMascota,
       (SELECT IdServicio FROM servicio WHERE Nombre = 'Limpieza dental'),
       NULL
FROM mascota m WHERE m.Nombre = 'Rocco';

INSERT INTO turno (Fecha, Hora, Estado, TipoTurno, Motivo, IdMascota, IdServicio, IdVeterinario)
SELECT '{F(hoy, 12)}', '16:30:00', 'Confirmado', 'Servicio', 'Baño y peluquería',
       m.IdMascota,
       (SELECT IdServicio FROM servicio WHERE Nombre = 'Baño y peluquería'),
       NULL
FROM mascota m WHERE m.Nombre = 'Mía';

INSERT INTO turno (Fecha, Hora, Estado, TipoTurno, Motivo, IdMascota, IdServicio, IdVeterinario)
SELECT '{F(hoy, -9)}', '11:30:00', 'Realizado', 'Servicio', 'Baño y peluquería',
       m.IdMascota,
       (SELECT IdServicio FROM servicio WHERE Nombre = 'Baño y peluquería'),
       NULL
FROM mascota m WHERE m.Nombre = 'Trufa';
");

            // 14. Consultas registradas
            migrationBuilder.Sql($@"
INSERT INTO consulta
    (Fecha, Motivo, Diagnostico, Tratamiento, Observaciones, Precio,
     IdMascota, IdVeterinario, IdTipoConsulta, IdTurno)
SELECT '{F(hoy, -7)}', 'Revisión general', 'Gingivitis leve',
       'Limpieza dental y control en 6 meses',
       'Se recomienda mejorar la higiene bucal.',
       800.00, m.IdMascota,
       (SELECT v.IdEmpleado FROM veterinario v
        JOIN empleado e ON e.IdEmpleado = v.IdEmpleado
        WHERE e.Documento = 'EMP-0003'),
       (SELECT IdTipoConsulta FROM tipoconsulta WHERE Nombre = 'Consulta general'),
       t.IdTurno
FROM mascota m
JOIN turno t ON t.IdMascota = m.IdMascota
    AND t.Fecha = '{F(hoy, -7)}'
    AND t.TipoTurno = 'Consulta'
WHERE m.Nombre = 'Michi';

INSERT INTO consulta
    (Fecha, Motivo, Diagnostico, Tratamiento, Observaciones, Precio,
     IdMascota, IdVeterinario, IdTipoConsulta, IdTurno)
SELECT '{F(hoy, -1)}', 'Control de peso', 'Peso dentro del rango ideal',
       'Mantener la alimentación actual', 'Próximo control en 3 meses.',
       600.00, m.IdMascota,
       (SELECT v.IdEmpleado FROM veterinario v
        JOIN empleado e ON e.IdEmpleado = v.IdEmpleado
        WHERE e.Documento = 'EMP-0003'),
       (SELECT IdTipoConsulta FROM tipoconsulta WHERE Nombre = 'Control'),
       NULL
FROM mascota m WHERE m.Nombre = 'Firulais';

INSERT INTO consulta
    (Fecha, Motivo, Diagnostico, Tratamiento, Observaciones, Precio,
     IdMascota, IdVeterinario, IdTipoConsulta, IdTurno)
SELECT '{F(hoy, -20)}', 'Control general', 'Estado general saludable',
       'Sin tratamiento', 'Control preventivo anual.',
       800.00, m.IdMascota,
       (SELECT v.IdEmpleado FROM veterinario v
        JOIN empleado e ON e.IdEmpleado = v.IdEmpleado
        WHERE e.Documento = 'EMP-0003'),
       (SELECT IdTipoConsulta FROM tipoconsulta WHERE Nombre = 'Consulta general'),
       t.IdTurno
FROM mascota m
JOIN turno t ON t.IdMascota = m.IdMascota
    AND t.Fecha = '{F(hoy, -20)}'
    AND t.TipoTurno = 'Consulta'
WHERE m.Nombre = 'Nina';

INSERT INTO consulta
    (Fecha, Motivo, Diagnostico, Tratamiento, Observaciones, Precio,
     IdMascota, IdVeterinario, IdTipoConsulta, IdTurno)
SELECT '{F(hoy, -16)}', 'Revisión dermatológica', 'Dermatitis leve',
       'Baño medicado y control en 15 días',
       'Se indica shampoo hipoalergénico.',
       800.00, m.IdMascota,
       (SELECT v.IdEmpleado FROM veterinario v
        JOIN empleado e ON e.IdEmpleado = v.IdEmpleado
        WHERE e.Documento = 'EMP-0003'),
       (SELECT IdTipoConsulta FROM tipoconsulta WHERE Nombre = 'Consulta general'),
       t.IdTurno
FROM mascota m
JOIN turno t ON t.IdMascota = m.IdMascota
    AND t.Fecha = '{F(hoy, -16)}'
    AND t.TipoTurno = 'Consulta'
WHERE m.Nombre = 'Salem';

INSERT INTO consulta
    (Fecha, Motivo, Diagnostico, Tratamiento, Observaciones, Precio,
     IdMascota, IdVeterinario, IdTipoConsulta, IdTurno)
SELECT '{F(hoy, -12)}', 'Control de articulaciones', 'Artrosis incipiente',
       'Suplemento articular diario',
       'Evitar ejercicio de alto impacto.',
       600.00, m.IdMascota,
       (SELECT v.IdEmpleado FROM veterinario v
        JOIN empleado e ON e.IdEmpleado = v.IdEmpleado
        WHERE e.Documento = 'EMP-0003'),
       (SELECT IdTipoConsulta FROM tipoconsulta WHERE Nombre = 'Control'),
       t.IdTurno
FROM mascota m
JOIN turno t ON t.IdMascota = m.IdMascota
    AND t.Fecha = '{F(hoy, -12)}'
    AND t.TipoTurno = 'Consulta'
WHERE m.Nombre = 'Max';

INSERT INTO consulta
    (Fecha, Motivo, Diagnostico, Tratamiento, Observaciones, Precio,
     IdMascota, IdVeterinario, IdTipoConsulta, IdTurno)
SELECT '{F(hoy, -8)}', 'Chequeo general', 'Sin hallazgos relevantes',
       'Ninguno', 'Mascota en buen estado general.',
       800.00, m.IdMascota,
       (SELECT v.IdEmpleado FROM veterinario v
        JOIN empleado e ON e.IdEmpleado = v.IdEmpleado
        WHERE e.Documento = 'EMP-0003'),
       (SELECT IdTipoConsulta FROM tipoconsulta WHERE Nombre = 'Consulta general'),
       t.IdTurno
FROM mascota m
JOIN turno t ON t.IdMascota = m.IdMascota
    AND t.Fecha = '{F(hoy, -8)}'
    AND t.TipoTurno = 'Consulta'
WHERE m.Nombre = 'Kira';

INSERT INTO consulta
    (Fecha, Motivo, Diagnostico, Tratamiento, Observaciones, Precio,
     IdMascota, IdVeterinario, IdTipoConsulta, IdTurno)
SELECT '{F(hoy, -4)}', 'Control de peso', 'Peso adecuado para la edad',
       'Mantener alimentación actual', 'Próximo control en 6 meses.',
       600.00, m.IdMascota,
       (SELECT v.IdEmpleado FROM veterinario v
        JOIN empleado e ON e.IdEmpleado = v.IdEmpleado
        WHERE e.Documento = 'EMP-0003'),
       (SELECT IdTipoConsulta FROM tipoconsulta WHERE Nombre = 'Control'),
       t.IdTurno
FROM mascota m
JOIN turno t ON t.IdMascota = m.IdMascota
    AND t.Fecha = '{F(hoy, -4)}'
    AND t.TipoTurno = 'Consulta'
WHERE m.Nombre = 'Milo';

INSERT INTO consulta
    (Fecha, Motivo, Diagnostico, Tratamiento, Observaciones, Precio,
     IdMascota, IdVeterinario, IdTipoConsulta, IdTurno)
SELECT '{F(hoy, -1)}', 'Revisión general', 'Saludable',
       'Ninguno', 'Sin observaciones.',
       800.00, m.IdMascota,
       (SELECT v.IdEmpleado FROM veterinario v
        JOIN empleado e ON e.IdEmpleado = v.IdEmpleado
        WHERE e.Documento = 'EMP-0003'),
       (SELECT IdTipoConsulta FROM tipoconsulta WHERE Nombre = 'Consulta general'),
       t.IdTurno
FROM mascota m
JOIN turno t ON t.IdMascota = m.IdMascota
    AND t.Fecha = '{F(hoy, -1)}'
    AND t.TipoTurno = 'Consulta'
WHERE m.Nombre = 'Pelusa';

INSERT INTO consulta
    (Fecha, Motivo, Diagnostico, Tratamiento, Observaciones, Precio,
     IdMascota, IdVeterinario, IdTipoConsulta, IdTurno)
SELECT '{F(hoy, -6)}', 'Control general', 'Estado general saludable',
       'Sin tratamiento', 'Control preventivo anual.',
       800.00, m.IdMascota,
       (SELECT v.IdEmpleado FROM veterinario v
        JOIN empleado e ON e.IdEmpleado = v.IdEmpleado
        WHERE e.Documento = 'EMP-0003'),
       (SELECT IdTipoConsulta FROM tipoconsulta WHERE Nombre = 'Consulta general'),
       t.IdTurno
FROM mascota m
JOIN turno t ON t.IdMascota = m.IdMascota
    AND t.Fecha = '{F(hoy, -6)}'
    AND t.TipoTurno = 'Consulta'
WHERE m.Nombre = 'Trufa';
");

            // 15. Servicios registrados
            migrationBuilder.Sql($@"
INSERT INTO serviciomascota
    (Fecha, Precio, Observaciones, IdMascota, IdServicio, IdEmpleado)
SELECT '{F(hoy, -3)}', 350.00, 'Uñas cortadas sin complicaciones.',
       m.IdMascota,
       (SELECT IdServicio FROM servicio WHERE Nombre = 'Corte de uñas'),
       (SELECT IdEmpleado FROM empleado WHERE Documento = 'EMP-0003')
FROM mascota m WHERE m.Nombre = 'Michi';

INSERT INTO serviciomascota
    (Fecha, Precio, Observaciones, IdMascota, IdServicio, IdEmpleado)
SELECT '{F(hoy, -10)}', 900.00, 'Baño y secado completo, sin incidencias.',
       m.IdMascota,
       (SELECT IdServicio FROM servicio WHERE Nombre = 'Baño y peluquería'),
       (SELECT IdEmpleado FROM empleado WHERE Documento = 'EMP-0002')
FROM mascota m WHERE m.Nombre = 'Rocky';

INSERT INTO serviciomascota
    (Fecha, Precio, Observaciones, IdMascota, IdServicio, IdEmpleado)
SELECT '{F(hoy, -20)}', 900.00, 'Baño y secado completo, sin incidencias.',
       m.IdMascota,
       (SELECT IdServicio FROM servicio WHERE Nombre = 'Baño y peluquería'),
       (SELECT IdEmpleado FROM empleado WHERE Documento = 'EMP-0002')
FROM mascota m WHERE m.Nombre = 'Nina';

INSERT INTO serviciomascota
    (Fecha, Precio, Observaciones, IdMascota, IdServicio, IdEmpleado)
SELECT '{F(hoy, -16)}', 500.00, 'Cepillado profundo, se retiró bastante pelo muerto.',
       m.IdMascota,
       (SELECT IdServicio FROM servicio WHERE Nombre = 'Cepillado'),
       (SELECT IdEmpleado FROM empleado WHERE Documento = 'EMP-0002')
FROM mascota m WHERE m.Nombre = 'Salem';

INSERT INTO serviciomascota
    (Fecha, Precio, Observaciones, IdMascota, IdServicio, IdEmpleado)
SELECT '{F(hoy, -12)}', 1000.00, 'Esquila completa sin complicaciones.',
       m.IdMascota,
       (SELECT IdServicio FROM servicio WHERE Nombre = 'Esquila'),
       (SELECT IdEmpleado FROM empleado WHERE Documento = 'EMP-0003')
FROM mascota m WHERE m.Nombre = 'Max';

INSERT INTO serviciomascota
    (Fecha, Precio, Observaciones, IdMascota, IdServicio, IdEmpleado)
SELECT '{F(hoy, -8)}', 400.00, 'Oídos limpios, sin signos de infección.',
       m.IdMascota,
       (SELECT IdServicio FROM servicio WHERE Nombre = 'Limpieza de oídos'),
       (SELECT IdEmpleado FROM empleado WHERE Documento = 'EMP-0003')
FROM mascota m WHERE m.Nombre = 'Kira';

INSERT INTO serviciomascota
    (Fecha, Precio, Observaciones, IdMascota, IdServicio, IdEmpleado)
SELECT '{F(hoy, -4)}', 1100.00, 'Baño sanitario completo, sin incidencias.',
       m.IdMascota,
       (SELECT IdServicio FROM servicio WHERE Nombre = 'Baño sanitario'),
       (SELECT IdEmpleado FROM empleado WHERE Documento = 'EMP-0002')
FROM mascota m WHERE m.Nombre = 'Milo';

INSERT INTO serviciomascota
    (Fecha, Precio, Observaciones, IdMascota, IdServicio, IdEmpleado)
SELECT '{F(hoy, -1)}', 350.00, 'Uñas cortadas sin complicaciones.',
       m.IdMascota,
       (SELECT IdServicio FROM servicio WHERE Nombre = 'Corte de uñas'),
       (SELECT IdEmpleado FROM empleado WHERE Documento = 'EMP-0003')
FROM mascota m WHERE m.Nombre = 'Pelusa';

INSERT INTO serviciomascota
    (Fecha, Precio, Observaciones, IdMascota, IdServicio, IdEmpleado)
SELECT '{F(hoy, -9)}', 900.00, 'Baño y secado completo, sin incidencias.',
       m.IdMascota,
       (SELECT IdServicio FROM servicio WHERE Nombre = 'Baño y peluquería'),
       (SELECT IdEmpleado FROM empleado WHERE Documento = 'EMP-0002')
FROM mascota m WHERE m.Nombre = 'Trufa';
");

            // 16. Compras a proveedores
            migrationBuilder.Sql($@"
INSERT INTO compra (Fecha, Total, IdProveedor)
SELECT '{F(hoy, -30)}', 0, IdProveedor
FROM proveedor WHERE Nombre = 'Nutrición Animal del Sur';

INSERT INTO compra (Fecha, Total, IdProveedor)
SELECT '{F(hoy, -22)}', 0, IdProveedor
FROM proveedor WHERE Nombre = 'Importadora Mascotas Uruguay';

INSERT INTO compra (Fecha, Total, IdProveedor)
SELECT '{F(hoy, -15)}', 0, IdProveedor
FROM proveedor WHERE Nombre = 'Farmacia Veterinaria Central';
");

            // 17. Detalles de compra
            migrationBuilder.Sql($@"
INSERT INTO detallecompra (IdCompra, IdProducto, Cantidad, PrecioCompra, Subtotal)
SELECT c.IdCompra, p.IdProducto, t.Cantidad, p.CostoCompra, p.CostoCompra * t.Cantidad
FROM compra c
CROSS JOIN (
    SELECT 'Alimento Canino Adulto 15 kg' AS Producto, 10 AS Cantidad
    UNION ALL SELECT 'Alimento Canino Cachorro 10 kg', 12
    UNION ALL SELECT 'Alimento Gato Adulto 10 kg', 8
    UNION ALL SELECT 'Alimento Húmedo Lata 400 g', 24
) t
JOIN producto p ON p.Nombre = t.Producto
WHERE c.Fecha = '{F(hoy, -30)}';

INSERT INTO detallecompra (IdCompra, IdProducto, Cantidad, PrecioCompra, Subtotal)
SELECT c.IdCompra, p.IdProducto, t.Cantidad, p.CostoCompra, p.CostoCompra * t.Cantidad
FROM compra c
CROSS JOIN (
    SELECT 'Pelota de Goma con Sonido' AS Producto, 10 AS Cantidad
    UNION ALL SELECT 'Cuerda Trenzada para Perro', 8
    UNION ALL SELECT 'Kong Clásico Mediano', 6
    UNION ALL SELECT 'Collar Ajustable', 5
    UNION ALL SELECT 'Comedero Doble Acero', 4
) t
JOIN producto p ON p.Nombre = t.Producto
WHERE c.Fecha = '{F(hoy, -22)}';

INSERT INTO detallecompra (IdCompra, IdProducto, Cantidad, PrecioCompra, Subtotal)
SELECT c.IdCompra, p.IdProducto, t.Cantidad, p.CostoCompra, p.CostoCompra * t.Cantidad
FROM compra c
CROSS JOIN (
    SELECT 'Antipulgas Pipeta 10-20 kg' AS Producto, 10 AS Cantidad
    UNION ALL SELECT 'Desparasitante Oral 10 kg', 8
    UNION ALL SELECT 'Shampoo Hipoalergénico 500 ml', 6
    UNION ALL SELECT 'Arena Sanitaria 10 kg', 12
) t
JOIN producto p ON p.Nombre = t.Producto
WHERE c.Fecha = '{F(hoy, -15)}';

UPDATE compra c
SET Total = (
    SELECT COALESCE(SUM(d.Subtotal), 0)
    FROM detallecompra d
    WHERE d.IdCompra = c.IdCompra
)
WHERE c.Fecha IN ('{F(hoy, -30)}', '{F(hoy, -22)}', '{F(hoy, -15)}');
");

            // 18. Ventas a clientes
            migrationBuilder.Sql($@"
INSERT INTO venta (Fecha, Total, IdCliente)
SELECT '{F(hoy, -18)} 10:15:00', 0, IdCliente
FROM cliente WHERE Documento = 'CLI-0002';

INSERT INTO venta (Fecha, Total, IdCliente)
SELECT '{F(hoy, -12)} 11:40:00', 0, IdCliente
FROM cliente WHERE Documento = 'CLI-0004';

INSERT INTO venta (Fecha, Total, IdCliente)
SELECT '{F(hoy, -9)} 16:20:00', 0, IdCliente
FROM cliente WHERE Documento = 'CLI-0007';

INSERT INTO venta (Fecha, Total, IdCliente)
SELECT '{F(hoy, -5)} 09:50:00', 0, IdCliente
FROM cliente WHERE Documento = 'CLI-0010';

INSERT INTO venta (Fecha, Total, IdCliente)
SELECT '{F(hoy, -2)} 15:10:00', 0, IdCliente
FROM cliente WHERE Documento = 'CLI-0013';

INSERT INTO venta (Fecha, Total, IdCliente)
SELECT '{F(hoy, -1)} 16:30:00', 0, IdCliente
FROM cliente WHERE Documento = 'CLI-0015';
");

            // 19. Detalles de venta
            migrationBuilder.Sql($@"
INSERT INTO detalleventa (IdVenta, IdProducto, Cantidad, PrecioVenta, Subtotal)
SELECT v.IdVenta, p.IdProducto, t.Cantidad, p.PrecioVenta, p.PrecioVenta * t.Cantidad
FROM venta v
CROSS JOIN (
    SELECT 'Alimento Canino Adulto 15 kg' AS Producto, 1 AS Cantidad
    UNION ALL SELECT 'Pelota de Goma con Sonido', 2
) t
JOIN producto p ON p.Nombre = t.Producto
WHERE v.Fecha = '{F(hoy, -18)} 10:15:00';

INSERT INTO detalleventa (IdVenta, IdProducto, Cantidad, PrecioVenta, Subtotal)
SELECT v.IdVenta, p.IdProducto, t.Cantidad, p.PrecioVenta, p.PrecioVenta * t.Cantidad
FROM venta v
CROSS JOIN (
    SELECT 'Alimento Gato Adulto 10 kg' AS Producto, 1 AS Cantidad
    UNION ALL SELECT 'Arena Sanitaria 10 kg', 2
    UNION ALL SELECT 'Ratón de Peluche para Gato', 1
) t
JOIN producto p ON p.Nombre = t.Producto
WHERE v.Fecha = '{F(hoy, -12)} 11:40:00';

INSERT INTO detalleventa (IdVenta, IdProducto, Cantidad, PrecioVenta, Subtotal)
SELECT v.IdVenta, p.IdProducto, t.Cantidad, p.PrecioVenta, p.PrecioVenta * t.Cantidad
FROM venta v
CROSS JOIN (
    SELECT 'Antipulgas Pipeta 10-20 kg' AS Producto, 1 AS Cantidad
    UNION ALL SELECT 'Shampoo Hipoalergénico 500 ml', 1
) t
JOIN producto p ON p.Nombre = t.Producto
WHERE v.Fecha = '{F(hoy, -9)} 16:20:00';

INSERT INTO detalleventa (IdVenta, IdProducto, Cantidad, PrecioVenta, Subtotal)
SELECT v.IdVenta, p.IdProducto, t.Cantidad, p.PrecioVenta, p.PrecioVenta * t.Cantidad
FROM venta v
CROSS JOIN (
    SELECT 'Alimento Húmedo Lata 400 g' AS Producto, 6 AS Cantidad
    UNION ALL SELECT 'Comedero Doble Acero', 1
) t
JOIN producto p ON p.Nombre = t.Producto
WHERE v.Fecha = '{F(hoy, -5)} 09:50:00';

INSERT INTO detalleventa (IdVenta, IdProducto, Cantidad, PrecioVenta, Subtotal)
SELECT v.IdVenta, p.IdProducto, t.Cantidad, p.PrecioVenta, p.PrecioVenta * t.Cantidad
FROM venta v
CROSS JOIN (
    SELECT 'Kong Clásico Mediano' AS Producto, 1 AS Cantidad
    UNION ALL SELECT 'Cuerda Trenzada para Perro', 1
    UNION ALL SELECT 'Correa Retráctil 5 m', 1
) t
JOIN producto p ON p.Nombre = t.Producto
WHERE v.Fecha = '{F(hoy, -2)} 15:10:00';

INSERT INTO detalleventa (IdVenta, IdProducto, Cantidad, PrecioVenta, Subtotal)
SELECT v.IdVenta, p.IdProducto, t.Cantidad, p.PrecioVenta, p.PrecioVenta * t.Cantidad
FROM venta v
CROSS JOIN (
    SELECT 'Alimento Gato Esterilizado 7 kg' AS Producto, 1 AS Cantidad
    UNION ALL SELECT 'Toallitas Húmedas 80 u', 2
) t
JOIN producto p ON p.Nombre = t.Producto
WHERE v.Fecha = '{F(hoy, -1)} 16:30:00';

UPDATE venta v
SET Total = (
    SELECT COALESCE(SUM(d.Subtotal), 0)
    FROM detalleventa d
    WHERE d.IdVenta = v.IdVenta
)
WHERE v.Fecha IN (
    '{F(hoy, -18)} 10:15:00', '{F(hoy, -12)} 11:40:00',
    '{F(hoy, -9)} 16:20:00', '{F(hoy, -5)} 09:50:00',
    '{F(hoy, -2)} 15:10:00', '{F(hoy, -1)} 16:30:00'
);
");

            // 20. Gastos administrativos
            migrationBuilder.Sql($@"
INSERT INTO gasto (Fecha, Concepto, Importe, TipoGasto) VALUES
('{F(hoy, -30)}', 'Alquiler del local', 45000.00, 'Alquiler'),
('{F(hoy, -28)}', 'Sueldos y jornales', 120000.00, 'Sueldos'),
('{F(hoy, -25)}', 'Factura de energía eléctrica', 8500.00, 'Servicios'),
('{F(hoy, -20)}', 'Insumos de limpieza', 3200.00, 'Insumos'),
('{F(hoy, -10)}', 'Mantenimiento de equipos', 5600.00, 'Mantenimiento'),
('{F(hoy, -5)}', 'Publicidad en redes sociales', 4000.00, 'Publicidad');
");

            // 21. Catálogo de vacunas
            migrationBuilder.Sql(@"
INSERT INTO vacuna (Nombre, Descripcion, DuracionMeses, Precio) VALUES
('Antirrábica', 'Vacuna contra la rabia canina y felina.', 12, 450.00),
('Séxtuple Canina', 'Protección contra moquillo, parvovirus, hepatitis, leptospirosis, parainfluenza y adenovirus.', 12, 850.00),
('Quíntuple Felina', 'Protección contra panleucopenia, calicivirus, rinotraqueítis, leucemia y clamidiasis.', 12, 800.00),
('Leucemia Felina', 'Vacuna contra el virus de la leucemia felina.', 12, 950.00),
('Tos de las Perreras', 'Protección contra Bordetella bronchiseptica y parainfluenza.', 12, 600.00),
('Giardia', 'Vacuna contra Giardia lamblia.', 12, 700.00);
");

            // 22. Vacunaciones
            migrationBuilder.Sql($@"
INSERT INTO vacunacion (Fecha, ProximaFecha, Precio, Observaciones, IdMascota, IdVacuna)
SELECT t.Fecha, t.ProximaFecha, v.Precio, t.Observaciones, m.IdMascota, v.IdVacuna
FROM (
    SELECT 'Firulais' AS Mascota, 'Séxtuple Canina' AS Vacuna,
           '{F(hoy, -60)}' AS Fecha, '{F(hoy, 305)}' AS ProximaFecha,
           'Aplicada sin complicaciones.' AS Observaciones
    UNION ALL SELECT 'Michi', 'Quíntuple Felina', '{F(hoy, -90)}', '{F(hoy, 275)}', 'Control post vacunación sin novedades.'
    UNION ALL SELECT 'Luna', 'Séxtuple Canina', '{F(hoy, -45)}', '{F(hoy, 320)}', 'Aplicada sin complicaciones.'
    UNION ALL SELECT 'Rocky', 'Antirrábica', '{F(hoy, -120)}', '{F(hoy, 245)}', 'Sin reacciones adversas.'
    UNION ALL SELECT 'Nala', 'Quíntuple Felina', '{F(hoy, -75)}', '{F(hoy, 290)}', 'Control post vacunación sin novedades.'
    UNION ALL SELECT 'Toby', 'Séxtuple Canina', '{F(hoy, -100)}', '{F(hoy, 265)}', 'Aplicada sin complicaciones.'
    UNION ALL SELECT 'Bruno', 'Tos de las Perreras', '{F(hoy, -50)}', '{F(hoy, 315)}', 'Sin reacciones adversas.'
    UNION ALL SELECT 'Simba', 'Leucemia Felina', '{F(hoy, -80)}', '{F(hoy, 285)}', 'Control post vacunación sin novedades.'
    UNION ALL SELECT 'Kira', 'Giardia', '{F(hoy, -40)}', '{F(hoy, 325)}', 'Aplicada sin complicaciones.'
    UNION ALL SELECT 'Max', 'Séxtuple Canina', '{F(hoy, -110)}', '{F(hoy, 255)}', 'Sin reacciones adversas.'
) t
JOIN mascota m ON m.Nombre = t.Mascota
JOIN vacuna v ON v.Nombre = t.Vacuna;
");

            // 23. Recetas
            migrationBuilder.Sql($@"
INSERT INTO receta (Fecha, Indicaciones, IdConsulta)
SELECT c.Fecha,
       'Aplicar el shampoo sobre el pelaje húmedo, evitando ojos y oídos. Repetir según indicación.',
       c.IdConsulta
FROM consulta c
JOIN mascota m ON m.IdMascota = c.IdMascota
WHERE m.Nombre = 'Salem' AND c.Motivo = 'Revisión dermatológica';

INSERT INTO receta (Fecha, Indicaciones, IdConsulta)
SELECT c.Fecha,
       'Administrar con alimento. Control en 30 días.',
       c.IdConsulta
FROM consulta c
JOIN mascota m ON m.IdMascota = c.IdMascota
WHERE m.Nombre = 'Max' AND c.Motivo = 'Control de articulaciones';

INSERT INTO receta (Fecha, Indicaciones, IdConsulta)
SELECT c.Fecha,
       'Dieta controlada para mantenimiento de peso. Control en 60 días.',
       c.IdConsulta
FROM consulta c
JOIN mascota m ON m.IdMascota = c.IdMascota
WHERE m.Nombre = 'Milo' AND c.Motivo = 'Control de peso';

INSERT INTO receta (Fecha, Indicaciones, IdConsulta)
SELECT c.Fecha,
       'Mantener dieta balanceada y control de porciones. Control en 90 días.',
       c.IdConsulta
FROM consulta c
JOIN mascota m ON m.IdMascota = c.IdMascota
WHERE m.Nombre = 'Firulais' AND c.Motivo = 'Control de peso';
");

            // 24. Detalles de receta
            migrationBuilder.Sql($@"
INSERT INTO detallereceta (IdReceta, IdProducto, Cantidad, Dosis, Frecuencia, Duracion)
SELECT r.IdReceta, p.IdProducto, 1,
       'Aplicar abundante', 'Cada 7 días', '4 semanas'
FROM receta r
JOIN consulta c ON c.IdConsulta = r.IdConsulta
JOIN mascota m ON m.IdMascota = c.IdMascota
JOIN producto p ON p.Nombre = 'Shampoo Hipoalergénico 500 ml'
WHERE m.Nombre = 'Salem';

INSERT INTO detallereceta (IdReceta, IdProducto, Cantidad, Dosis, Frecuencia, Duracion)
SELECT r.IdReceta, p.IdProducto, 1,
       '1 comprimido', 'Cada 24 horas', '30 días'
FROM receta r
JOIN consulta c ON c.IdConsulta = r.IdConsulta
JOIN mascota m ON m.IdMascota = c.IdMascota
JOIN producto p ON p.Nombre = 'Vitaminas Articulares 60 u'
WHERE m.Nombre = 'Max';

INSERT INTO detallereceta (IdReceta, IdProducto, Cantidad, Dosis, Frecuencia, Duracion)
SELECT r.IdReceta, p.IdProducto, 1,
       '5 ml', 'Cada 24 horas', '30 días'
FROM receta r
JOIN consulta c ON c.IdConsulta = r.IdConsulta
JOIN mascota m ON m.IdMascota = c.IdMascota
JOIN producto p ON p.Nombre = 'Suplemento Calcio 250 ml'
WHERE m.Nombre = 'Max';

INSERT INTO detallereceta (IdReceta, IdProducto, Cantidad, Dosis, Frecuencia, Duracion)
SELECT r.IdReceta, p.IdProducto, 1,
       'Según tabla del envase', 'Diario', '60 días'
FROM receta r
JOIN consulta c ON c.IdConsulta = r.IdConsulta
JOIN mascota m ON m.IdMascota = c.IdMascota
JOIN producto p ON p.Nombre = 'Alimento Gato Esterilizado 7 kg'
WHERE m.Nombre = 'Milo';

INSERT INTO detallereceta (IdReceta, IdProducto, Cantidad, Dosis, Frecuencia, Duracion)
SELECT r.IdReceta, p.IdProducto, 1,
       'Según tabla del envase', 'Diario', '90 días'
FROM receta r
JOIN consulta c ON c.IdConsulta = r.IdConsulta
JOIN mascota m ON m.IdMascota = c.IdMascota
JOIN producto p ON p.Nombre = 'Alimento Canino Adulto 15 kg'
WHERE m.Nombre = 'Firulais';
");

            // 25. Reseñas de clientes sobre consultas y servicios pasados
            migrationBuilder.Sql($@"
INSERT INTO resena (IdCliente, IdServicioMascota, IdConsulta, Calificacion, Comentario, Fecha)
SELECT c.IdCliente, NULL, co.IdConsulta, 5,
       'Excelente atención. El veterinario explicó todo con mucha claridad y dedicación.',
       '{F(hoy, -7)} 10:30:00'
FROM cliente c
JOIN mascota m ON m.IdCliente = c.IdCliente
JOIN consulta co ON co.IdMascota = m.IdMascota AND co.Fecha = '{F(hoy, -7)}'
WHERE c.Documento = 'CLI-0001' AND m.Nombre = 'Michi';

INSERT INTO resena (IdCliente, IdServicioMascota, IdConsulta, Calificacion, Comentario, Fecha)
SELECT c.IdCliente, NULL, co.IdConsulta, 5,
       'Muy conforme con el control. Trato cálido y profesional con mi mascota.',
       '{F(hoy, -1)} 16:00:00'
FROM cliente c
JOIN mascota m ON m.IdCliente = c.IdCliente
JOIN consulta co ON co.IdMascota = m.IdMascota AND co.Fecha = '{F(hoy, -1)}'
WHERE c.Documento = 'CLI-0002' AND m.Nombre = 'Pelusa';

INSERT INTO resena (IdCliente, IdServicioMascota, IdConsulta, Calificacion, Comentario, Fecha)
SELECT c.IdCliente, sm.IdServicioMascota, NULL, 4,
       'Muy buen baño y peluquería, quedó impecable. Tardaron un poco más de lo previsto.',
       '{F(hoy, -10)} 12:00:00'
FROM cliente c
JOIN mascota m ON m.IdCliente = c.IdCliente
JOIN serviciomascota sm ON sm.IdMascota = m.IdMascota AND sm.Fecha = '{F(hoy, -10)}'
WHERE c.Documento = 'CLI-0003' AND m.Nombre = 'Rocky';

INSERT INTO resena (IdCliente, IdServicioMascota, IdConsulta, Calificacion, Comentario, Fecha)
SELECT c.IdCliente, sm.IdServicioMascota, NULL, 5,
       'El servicio de baño y peluquería superó mis expectativas. Nina quedó hermosa.',
       '{F(hoy, -20)} 17:30:00'
FROM cliente c
JOIN mascota m ON m.IdCliente = c.IdCliente
JOIN serviciomascota sm ON sm.IdMascota = m.IdMascota AND sm.Fecha = '{F(hoy, -20)}'
WHERE c.Documento = 'CLI-0011' AND m.Nombre = 'Nina';

INSERT INTO resena (IdCliente, IdServicioMascota, IdConsulta, Calificacion, Comentario, Fecha)
SELECT c.IdCliente, NULL, co.IdConsulta, 5,
       'La revisión fue muy completa y me dieron indicaciones claras para el cuidado en casa.',
       '{F(hoy, -16)} 12:00:00'
FROM cliente c
JOIN mascota m ON m.IdCliente = c.IdCliente
JOIN consulta co ON co.IdMascota = m.IdMascota AND co.Fecha = '{F(hoy, -16)}'
WHERE c.Documento = 'CLI-0012' AND m.Nombre = 'Salem';

INSERT INTO resena (IdCliente, IdServicioMascota, IdConsulta, Calificacion, Comentario, Fecha)
SELECT c.IdCliente, sm.IdServicioMascota, NULL, 4,
       'La esquila quedó muy prolija. Buena atención y puntualidad.',
       '{F(hoy, -12)} 18:00:00'
FROM cliente c
JOIN mascota m ON m.IdCliente = c.IdCliente
JOIN serviciomascota sm ON sm.IdMascota = m.IdMascota AND sm.Fecha = '{F(hoy, -12)}'
WHERE c.Documento = 'CLI-0013' AND m.Nombre = 'Max';

INSERT INTO resena (IdCliente, IdServicioMascota, IdConsulta, Calificacion, Comentario, Fecha)
SELECT c.IdCliente, NULL, co.IdConsulta, 5,
       'Muy buena experiencia. Kira salió tranquila y bien atendida.',
       '{F(hoy, -8)} 11:00:00'
FROM cliente c
JOIN mascota m ON m.IdCliente = c.IdCliente
JOIN consulta co ON co.IdMascota = m.IdMascota AND co.Fecha = '{F(hoy, -8)}'
WHERE c.Documento = 'CLI-0014' AND m.Nombre = 'Kira';

INSERT INTO resena (IdCliente, IdServicioMascota, IdConsulta, Calificacion, Comentario, Fecha)
SELECT c.IdCliente, sm.IdServicioMascota, NULL, 5,
       'El baño sanitario fue impecable y el trato con Milo fue excelente.',
       '{F(hoy, -4)} 17:30:00'
FROM cliente c
JOIN mascota m ON m.IdCliente = c.IdCliente
JOIN serviciomascota sm ON sm.IdMascota = m.IdMascota AND sm.Fecha = '{F(hoy, -4)}'
WHERE c.Documento = 'CLI-0015' AND m.Nombre = 'Milo';

INSERT INTO resena (IdCliente, IdServicioMascota, IdConsulta, Calificacion, Comentario, Fecha)
SELECT c.IdCliente, NULL, co.IdConsulta, 5,
       'Primera visita con Trufa y quedé muy conforme. Atención cercana y profesional.',
       '{F(hoy, -6)} 10:30:00'
FROM cliente c
JOIN mascota m ON m.IdCliente = c.IdCliente
JOIN consulta co ON co.IdMascota = m.IdMascota AND co.Fecha = '{F(hoy, -6)}'
WHERE c.Documento = 'CLI-0016' AND m.Nombre = 'Trufa';

INSERT INTO resena (IdCliente, IdServicioMascota, IdConsulta, Calificacion, Comentario, Fecha)
SELECT c.IdCliente, sm.IdServicioMascota, NULL, 4,
       'Buen servicio de peluquería. Trufa quedó cómoda y bien cuidada.',
       '{F(hoy, -9)} 13:00:00'
FROM cliente c
JOIN mascota m ON m.IdCliente = c.IdCliente
JOIN serviciomascota sm ON sm.IdMascota = m.IdMascota AND sm.Fecha = '{F(hoy, -9)}'
WHERE c.Documento = 'CLI-0016' AND m.Nombre = 'Trufa';
");

            // 24. Contrataciones de los empleados
            migrationBuilder.Sql(@"
INSERT INTO contratacion (IdEmpleado, FechaInicio, FechaFin, Sueldo, TipoContrato)
SELECT e.IdEmpleado, t.FechaInicio, t.FechaFin, t.Sueldo, t.TipoContrato
FROM (
    SELECT 'EMP-0001' AS Documento, '2022-01-10' AS FechaInicio, '2023-01-09' AS FechaFin, 90000.00 AS Sueldo, 'Plazo fijo' AS TipoContrato
    UNION ALL SELECT 'EMP-0001', '2023-01-10', NULL, 110000.00, 'Indefinido'
    UNION ALL SELECT 'EMP-0002', '2022-03-01', '2023-02-28', 48000.00, 'Plazo fijo'
    UNION ALL SELECT 'EMP-0002', '2023-03-01', NULL, 56000.00, 'Indefinido'
    UNION ALL SELECT 'EMP-0003', '2021-06-01', '2022-05-31', 85000.00, 'Plazo fijo'
    UNION ALL SELECT 'EMP-0003', '2022-06-01', NULL, 105000.00, 'Indefinido'
    UNION ALL SELECT 'EMP-0004', '2023-04-01', '2024-03-31', 42000.00, 'Plazo fijo'
    UNION ALL SELECT 'EMP-0004', '2024-04-01', NULL, 50000.00, 'Indefinido'
    UNION ALL SELECT 'EMP-0005', '2023-08-15', '2024-08-14', 44000.00, 'Plazo fijo'
    UNION ALL SELECT 'EMP-0005', '2024-08-15', NULL, 52000.00, 'Indefinido'
    UNION ALL SELECT 'EMP-0006', '2022-10-01', '2023-09-30', 39000.00, 'Plazo fijo'
    UNION ALL SELECT 'EMP-0006', '2023-10-01', NULL, 46000.00, 'Indefinido'
    UNION ALL SELECT 'EMP-0007', '2022-02-01', '2023-01-31', 82000.00, 'Plazo fijo'
    UNION ALL SELECT 'EMP-0007', '2023-02-01', NULL, 100000.00, 'Indefinido'
) t
JOIN empleado e ON e.Documento = t.Documento;
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            var hoy = DateTime.Today;

            migrationBuilder.Sql($@"
DELETE FROM resena
WHERE IdCliente IN (
    SELECT IdCliente FROM cliente
    WHERE Documento BETWEEN 'CLI-0001' AND 'CLI-0016'
);

DELETE FROM detallereceta
WHERE IdReceta IN (
    SELECT r.IdReceta FROM receta r
    JOIN consulta c ON c.IdConsulta = r.IdConsulta
    WHERE c.IdMascota IN (
        SELECT IdMascota FROM mascota WHERE Nombre IN (
            'Firulais', 'Michi', 'Luna', 'Rocky', 'Bruno', 'Nala', 'Toby',
            'Simba', 'Mora', 'Coco', 'Oliver', 'Nina', 'Salem', 'Max',
            'Kira', 'Milo', 'Pelusa', 'Rocco', 'Mía', 'Trufa'
        )
    )
);

DELETE FROM receta
WHERE IdConsulta IN (
    SELECT IdConsulta FROM consulta
    WHERE IdMascota IN (
        SELECT IdMascota FROM mascota WHERE Nombre IN (
            'Firulais', 'Michi', 'Luna', 'Rocky', 'Bruno', 'Nala', 'Toby',
            'Simba', 'Mora', 'Coco', 'Oliver', 'Nina', 'Salem', 'Max',
            'Kira', 'Milo', 'Pelusa', 'Rocco', 'Mía', 'Trufa'
        )
    )
);

DELETE FROM vacunacion
WHERE IdMascota IN (
    SELECT IdMascota FROM mascota WHERE Nombre IN (
        'Firulais', 'Michi', 'Luna', 'Rocky', 'Bruno', 'Nala', 'Toby',
        'Simba', 'Mora', 'Coco', 'Oliver', 'Nina', 'Salem', 'Max',
        'Kira', 'Milo', 'Pelusa', 'Rocco', 'Mía', 'Trufa'
    )
);

DELETE FROM vacuna
WHERE Nombre IN (
    'Antirrábica', 'Séxtuple Canina', 'Quíntuple Felina',
    'Leucemia Felina', 'Tos de las Perreras', 'Giardia'
);

DELETE FROM detalleventa
WHERE IdVenta IN (
    SELECT IdVenta FROM venta WHERE Fecha IN (
        '{F(hoy, -18)} 10:15:00', '{F(hoy, -12)} 11:40:00',
        '{F(hoy, -9)} 16:20:00', '{F(hoy, -5)} 09:50:00',
        '{F(hoy, -2)} 15:10:00', '{F(hoy, -1)} 16:30:00'
    )
);

DELETE FROM venta
WHERE Fecha IN (
    '{F(hoy, -18)} 10:15:00', '{F(hoy, -12)} 11:40:00',
    '{F(hoy, -9)} 16:20:00', '{F(hoy, -5)} 09:50:00',
    '{F(hoy, -2)} 15:10:00', '{F(hoy, -1)} 16:30:00'
);

DELETE FROM detallecompra
WHERE IdCompra IN (
    SELECT IdCompra FROM compra
    WHERE Fecha IN ('{F(hoy, -30)}', '{F(hoy, -22)}', '{F(hoy, -15)}')
);

DELETE FROM compra
WHERE Fecha IN ('{F(hoy, -30)}', '{F(hoy, -22)}', '{F(hoy, -15)}');

DELETE FROM gasto
WHERE Concepto IN (
    'Alquiler del local', 'Sueldos y jornales',
    'Factura de energía eléctrica', 'Insumos de limpieza',
    'Mantenimiento de equipos', 'Publicidad en redes sociales'
);

DELETE FROM serviciomascota
WHERE IdMascota IN (
    SELECT IdMascota FROM mascota WHERE Nombre IN (
        'Firulais', 'Michi', 'Luna', 'Rocky', 'Bruno', 'Nala', 'Toby',
        'Simba', 'Mora', 'Coco', 'Oliver', 'Nina', 'Salem', 'Max',
        'Kira', 'Milo', 'Pelusa', 'Rocco', 'Mía', 'Trufa'
    )
);

DELETE FROM consulta
WHERE IdMascota IN (
    SELECT IdMascota FROM mascota WHERE Nombre IN (
        'Firulais', 'Michi', 'Luna', 'Rocky', 'Bruno', 'Nala', 'Toby',
        'Simba', 'Mora', 'Coco', 'Oliver', 'Nina', 'Salem', 'Max',
        'Kira', 'Milo', 'Pelusa', 'Rocco', 'Mía', 'Trufa'
    )
);

DELETE FROM turno
WHERE IdMascota IN (
    SELECT IdMascota FROM mascota WHERE Nombre IN (
        'Firulais', 'Michi', 'Luna', 'Rocky', 'Bruno', 'Nala', 'Toby',
        'Simba', 'Mora', 'Coco', 'Oliver', 'Nina', 'Salem', 'Max',
        'Kira', 'Milo', 'Pelusa', 'Rocco', 'Mía', 'Trufa'
    )
);

DELETE FROM usuario
WHERE NombreUsuario IN ('admin', 'recepcion', 'veterinario', 'veterinario2')
   OR NombreUsuario LIKE 'cliente%';

DELETE FROM mascota
WHERE Nombre IN (
    'Firulais', 'Michi', 'Luna', 'Rocky', 'Bruno', 'Nala', 'Toby',
    'Simba', 'Mora', 'Coco', 'Oliver', 'Nina', 'Salem', 'Max',
    'Kira', 'Milo', 'Pelusa', 'Rocco', 'Mía', 'Trufa'
);

DELETE FROM producto
WHERE Nombre IN (
    'Alimento Canino Adulto 15 kg', 'Alimento Canino Cachorro 10 kg',
    'Alimento Gato Adulto 10 kg', 'Alimento Gato Esterilizado 7 kg',
    'Alimento Húmedo Lata 400 g', 'Alimento Medicado Renal 2 kg',
    'Pelota de Goma con Sonido', 'Cuerda Trenzada para Perro',
    'Ratón de Peluche para Gato', 'Kong Clásico Mediano',
    'Antipulgas Pipeta 10-20 kg', 'Desparasitante Oral 10 kg',
    'Vitaminas Articulares 60 u', 'Suplemento Calcio 250 ml',
    'Gotas Óticas 20 ml', 'Shampoo Hipoalergénico 500 ml',
    'Jabón Antipulgas 250 ml', 'Arena Sanitaria 10 kg',
    'Toallitas Húmedas 80 u', 'Collar Ajustable',
    'Correa Retráctil 5 m', 'Cama Acolchada Mediana',
    'Comedero Doble Acero'
);

DELETE FROM proveedor
WHERE Nombre IN (
    'Nutrición Animal del Sur', 'Importadora Mascotas Uruguay',
    'Farmacia Veterinaria Central'
);

DELETE FROM categoriaproducto
WHERE Nombre IN ('Alimentos', 'Juguetes', 'Farmacia', 'Higiene', 'Accesorios');

DELETE FROM servicio
WHERE Nombre IN (
    'Baño y peluquería', 'Corte de uñas', 'Limpieza dental',
    'Esquila', 'Baño sanitario', 'Cepillado', 'Limpieza de oídos'
);

DELETE FROM tipoconsulta
WHERE Nombre IN ('Consulta general', 'Control', 'Emergencia');

DELETE FROM veterinario
WHERE IdEmpleado IN (
    SELECT IdEmpleado FROM empleado
    WHERE Documento IN (
        'EMP-0001', 'EMP-0002', 'EMP-0003', 'EMP-0004',
        'EMP-0005', 'EMP-0006', 'EMP-0007'
    )
);

DELETE FROM contratacion
WHERE IdEmpleado IN (
    SELECT IdEmpleado FROM empleado
    WHERE Documento IN (
        'EMP-0001', 'EMP-0002', 'EMP-0003', 'EMP-0004',
        'EMP-0005', 'EMP-0006', 'EMP-0007'
    )
);

DELETE FROM empleado
WHERE Documento IN (
    'EMP-0001', 'EMP-0002', 'EMP-0003', 'EMP-0004',
    'EMP-0005', 'EMP-0006', 'EMP-0007'
);

DELETE FROM cliente
WHERE Documento IN (
    'CLI-0001', 'CLI-0002', 'CLI-0003', 'CLI-0004', 'CLI-0005',
    'CLI-0006', 'CLI-0007', 'CLI-0008', 'CLI-0009', 'CLI-0010',
    'CLI-0011', 'CLI-0012', 'CLI-0013', 'CLI-0014', 'CLI-0015',
    'CLI-0016'
);

DELETE FROM cargo
WHERE Nombre IN (
    'Administrador', 'Recepcionista', 'Veterinario',
    'Auxiliar', 'Peluquero', 'Limpieza'
);
");
        }

        private static string F(DateTime fecha, int dias) =>
            fecha.AddDays(dias).ToString("yyyy-MM-dd");
    }
}
