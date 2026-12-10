-- ============================================================
-- Tramana - Gestion inteligente de inventario
-- Ejecutar una sola vez sobre la base veterinaria2.
-- El script es idempotente: no duplica columnas, productos,
-- proveedores ni ventas demo si ya fueron aplicados.
-- ============================================================

-- 0. MySQL Workbench trae "Safe Updates" activado: bloquea los UPDATE
--    que filtran por columnas que no son clave (error 1175) y corta el script.
SET @old_safe_updates := @@SQL_SAFE_UPDATES;
SET SQL_SAFE_UPDATES = 0;

-- 1. Columnas nuevas en producto
SET @col := (
    SELECT COUNT(*) FROM information_schema.COLUMNS
    WHERE TABLE_SCHEMA = DATABASE()
      AND TABLE_NAME = 'producto'
      AND COLUMN_NAME = 'StockMinimo'
);
SET @sql := IF(@col = 0,
    'ALTER TABLE producto ADD COLUMN StockMinimo INT NOT NULL DEFAULT 5',
    'SELECT ''StockMinimo ya existe'' AS info');
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

SET @col := (
    SELECT COUNT(*) FROM information_schema.COLUMNS
    WHERE TABLE_SCHEMA = DATABASE()
      AND TABLE_NAME = 'producto'
      AND COLUMN_NAME = 'DiasEntregaProveedor'
);
SET @sql := IF(@col = 0,
    'ALTER TABLE producto ADD COLUMN DiasEntregaProveedor INT NOT NULL DEFAULT 3',
    'SELECT ''DiasEntregaProveedor ya existe'' AS info');
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

-- 2. Categorias nuevas
INSERT INTO categoriaproducto (Nombre, Descripcion)
SELECT t.Nombre, t.Descripcion
FROM (
    SELECT 'Higiene y cuidado' AS Nombre,
           'Shampoos, antipulgas, arena sanitaria y cuidado diario.' AS Descripcion
    UNION ALL
    SELECT 'Accesorios',
           'Collares, correas, camas, comederos y transportadoras.'
    UNION ALL
    SELECT 'Salud y suplementos',
           'Antipulgas, vitaminas y suplementos nutricionales.'
) t
WHERE NOT EXISTS (
    SELECT 1 FROM categoriaproducto c WHERE c.Nombre = t.Nombre
);

-- 3. Proveedores nuevos
INSERT INTO proveedor (Nombre, Telefono, Mail, Direccion)
SELECT t.Nombre, t.Telefono, t.Mail, t.Direccion
FROM (
    SELECT 'Nutricion Animal del Sur' AS Nombre, '24023344' AS Telefono,
           'ventas@nutricionalsur.example' AS Mail, 'Av. Italia 2450' AS Direccion
    UNION ALL
    SELECT 'Importadora Mascotas Uruguay', '29087766',
           'pedidos@impmascotas.example', 'Camino Carrasco 4100'
    UNION ALL
    SELECT 'Farmacia Veterinaria Central', '24115599',
           'ventas@farmaciavet.example', 'Colonia 1234'
) t
WHERE NOT EXISTS (
    SELECT 1 FROM proveedor p WHERE p.Nombre = t.Nombre
);

-- 4. Limpieza del proveedor que tenia tabs literales
UPDATE proveedor
SET Nombre = TRIM(REPLACE(Nombre, CHAR(9), '')),
    Mail   = TRIM(REPLACE(Mail, CHAR(9), ''))
WHERE Nombre LIKE CONCAT('%', CHAR(9), '%')
   OR Mail LIKE CONCAT('%', CHAR(9), '%');

-- 5. Catalogo ampliado de productos
INSERT INTO producto
    (Nombre, Descripcion, CostoCompra, PrecioVenta, Stock, IdCategoria,
     StockMinimo, DiasEntregaProveedor)
SELECT t.Nombre, t.Descripcion, t.CostoCompra, t.PrecioVenta, t.Stock,
       c.IdCategoria, t.StockMinimo, t.DiasEntregaProveedor
FROM (
    -- Alimentos (categorias existentes: Alimento perros / Alimento gatos)
    SELECT 'Alimento Canino Adulto 15 kg' AS Nombre,
           'Alimento balanceado premium para perros adultos.' AS Descripcion,
           1450.00 AS CostoCompra, 2190.00 AS PrecioVenta, 15 AS Stock,
           'Alimento perros' AS Categoria, 8 AS StockMinimo, 4 AS DiasEntregaProveedor
    UNION ALL SELECT 'Alimento Canino Cachorro 10 kg',
           'Formula para cachorros con proteinas de alta calidad.',
           1180.00, 1790.00, 22, 'Alimento perros', 6, 4
    UNION ALL SELECT 'Alimento Gato Adulto 10 kg',
           'Alimento completo para gatos adultos.',
           1290.00, 1950.00, 6, 'Alimento gatos', 5, 5
    UNION ALL SELECT 'Alimento Gato Esterilizado 7 kg',
           'Control de peso para gatos esterilizados.',
           1120.00, 1690.00, 3, 'Alimento gatos', 4, 5
    UNION ALL SELECT 'Alimento Humedo Lata 400 g',
           'Alimento humedo sabor pollo y arroz.',
           95.00, 160.00, 48, 'Alimento perros', 12, 3
    UNION ALL SELECT 'Alimento Medicado Renal 2 kg',
           'Dieta veterinaria para gatos con problemas renales.',
           980.00, 1490.00, 6, 'Alimento gatos', 3, 7

    -- Juguetes
    UNION ALL SELECT 'Pelota de Goma con Sonido',
           'Pelota resistente con sonido para perros.',
           120.00, 260.00, 18, 'Juguetes', 5, 3
    UNION ALL SELECT 'Cuerda Trenzada para Perro',
           'Cuerda de algodon para juego y mordida.',
           85.00, 190.00, 7, 'Juguetes', 4, 3
    UNION ALL SELECT 'Raton de Peluche para Gato',
           'Juguete suave con cascabel para gatos.',
           60.00, 150.00, 25, 'Juguetes', 6, 3
    UNION ALL SELECT 'Kong Clasico Mediano',
           'Juguete rellenable de caucho natural.',
           420.00, 790.00, 4, 'Juguetes', 3, 5

    -- Bocadillos (categoria existente: Snacks)
    UNION ALL SELECT 'Hueso de Cuero Natural',
           'Masticable natural de cuero vacuno.',
           40.00, 110.00, 30, 'Snacks', 8, 3
    UNION ALL SELECT 'Snack Dental para Perro',
           'Snack masticable para higiene dental.',
           70.00, 160.00, 3, 'Snacks', 6, 3
    UNION ALL SELECT 'Premio de Pollo Deshidratado',
           'Premio natural de pechuga de pollo.',
           90.00, 210.00, 2, 'Snacks', 5, 4

    -- Higiene y cuidado
    UNION ALL SELECT 'Shampoo Hipoalergenico 500 ml',
           'Shampoo suave para pieles sensibles.',
           180.00, 350.00, 8, 'Higiene y cuidado', 4, 4
    UNION ALL SELECT 'Jabon Antipulgas 250 ml',
           'Jabon medicado contra pulgas y garrapatas.',
           210.00, 390.00, 11, 'Higiene y cuidado', 4, 4
    UNION ALL SELECT 'Arena Sanitaria 10 kg',
           'Arena aglomerante con control de olores.',
           320.00, 540.00, 20, 'Higiene y cuidado', 8, 3
    UNION ALL SELECT 'Cepillo Deslanador',
           'Cepillo para remover pelo muerto.',
           150.00, 320.00, 5, 'Higiene y cuidado', 3, 5
    UNION ALL SELECT 'Toallitas Humedas 80 u',
           'Toallitas de limpieza para mascotas.',
           95.00, 190.00, 16, 'Higiene y cuidado', 6, 3

    -- Accesorios
    UNION ALL SELECT 'Collar Ajustable',
           'Collar de nylon con hebilla metalica.',
           130.00, 290.00, 4, 'Accesorios', 3, 5
    UNION ALL SELECT 'Correa Retractil 5 m',
           'Correa retractil con freno y mango ergonomico.',
           380.00, 690.00, 6, 'Accesorios', 3, 5
    UNION ALL SELECT 'Cama Acolchada Mediana',
           'Cama acolchada lavable para perros medianos.',
           850.00, 1490.00, 2, 'Accesorios', 2, 7
    UNION ALL SELECT 'Comedero Doble Acero',
           'Comedero doble de acero inoxidable.',
           260.00, 490.00, 9, 'Accesorios', 3, 4
    UNION ALL SELECT 'Transportadora Mediana',
           'Transportadora rigida con ventilacion.',
           980.00, 1690.00, 3, 'Accesorios', 2, 7

    -- Salud y suplementos
    UNION ALL SELECT 'Antipulgas Pipeta 10-20 kg',
           'Pipeta antipulgas para perros de 10 a 20 kg.',
           340.00, 590.00, 14, 'Salud y suplementos', 6, 4
    UNION ALL SELECT 'Pipeta Antipulgas 20-40 kg',
           'Pipeta antipulgas para perros de 20 a 40 kg.',
           380.00, 650.00, 0, 'Salud y suplementos', 4, 4
    UNION ALL SELECT 'Vitaminas Articulares 60 u',
           'Suplemento para articulaciones y movilidad.',
           420.00, 750.00, 5, 'Salud y suplementos', 4, 6
    UNION ALL SELECT 'Suplemento Calcio 250 ml',
           'Calcio y fosforo para huesos fuertes.',
           260.00, 480.00, 1, 'Salud y suplementos', 3, 6
) t
JOIN categoriaproducto c ON c.Nombre = t.Categoria
WHERE NOT EXISTS (
    SELECT 1 FROM producto p WHERE p.Nombre = t.Nombre
);

-- 6. (Quitado) Ajustaba 'Lager', 'Juguetes' y 'Orejas de Vaca', productos que
--    no existen en la base: los productos viejos quedan con los valores por
--    defecto de StockMinimo (5) y DiasEntregaProveedor (3).

-- 7. Ventas demo de los ultimos 60 dias
--    Solo se siembran si todavia no hay historial anterior al mes actual.
--    Antes se miraba si habia ventas de hace mas de 30 dias, pero la base ya
--    trae ventas de prueba de noviembre y entonces nunca se sembraba nada.
--    Ahora se siembra si los productos del plan casi no tienen ventas
--    (el demo genera cientos de lineas; los datos de prueba, unas pocas).

-- Plan de demanda por producto para las 8 semanas del periodo demo.
DROP TEMPORARY TABLE IF EXISTS tmp_plan;

CREATE TEMPORARY TABLE tmp_plan (
    IdProducto INT NOT NULL,
    UnidadesPorVenta INT NOT NULL,
    VecesPorSemana INT NOT NULL,
    Precio DECIMAL(10,2) NOT NULL
);

INSERT INTO tmp_plan (IdProducto, UnidadesPorVenta, VecesPorSemana, Precio)
SELECT p.IdProducto, t.Unidades, t.Veces, p.PrecioVenta
FROM (
    SELECT 'Alimento Canino Adulto 15 kg' AS Nombre, 3 AS Unidades, 7 AS Veces
    -- (sin 'Orejas de Vaca': no existe) UNION ALL SELECT 'Orejas de Vaca', 1, 7
    UNION ALL SELECT 'Alimento Gato Adulto 10 kg', 1, 5
    UNION ALL SELECT 'Alimento Canino Cachorro 10 kg', 2, 3
    UNION ALL SELECT 'Alimento Humedo Lata 400 g', 2, 4
    UNION ALL SELECT 'Alimento Medicado Renal 2 kg', 1, 1
    UNION ALL SELECT 'Pelota de Goma con Sonido', 1, 3
    UNION ALL SELECT 'Cuerda Trenzada para Perro', 1, 2
    UNION ALL SELECT 'Raton de Peluche para Gato', 2, 2
    UNION ALL SELECT 'Kong Clasico Mediano', 1, 1
    UNION ALL SELECT 'Hueso de Cuero Natural', 2, 3
    UNION ALL SELECT 'Snack Dental para Perro', 1, 4
    UNION ALL SELECT 'Premio de Pollo Deshidratado', 1, 3
    UNION ALL SELECT 'Shampoo Hipoalergenico 500 ml', 1, 2
    UNION ALL SELECT 'Jabon Antipulgas 250 ml', 1, 1
    UNION ALL SELECT 'Arena Sanitaria 10 kg', 1, 4
    UNION ALL SELECT 'Cepillo Deslanador', 1, 1
    UNION ALL SELECT 'Toallitas Humedas 80 u', 1, 2
    UNION ALL SELECT 'Collar Ajustable', 1, 1
    UNION ALL SELECT 'Correa Retractil 5 m', 1, 1
    UNION ALL SELECT 'Cama Acolchada Mediana', 1, 1
    UNION ALL SELECT 'Comedero Doble Acero', 1, 1
    UNION ALL SELECT 'Transportadora Mediana', 1, 1
    UNION ALL SELECT 'Antipulgas Pipeta 10-20 kg', 1, 3
    UNION ALL SELECT 'Pipeta Antipulgas 20-40 kg', 1, 2
    UNION ALL SELECT 'Vitaminas Articulares 60 u', 1, 1
    UNION ALL SELECT 'Suplemento Calcio 250 ml', 1, 2
    -- (sin 'Lager': no existe) UNION ALL SELECT 'Lager', 1, 7
    -- (sin 'Juguetes': no existe) UNION ALL SELECT 'Juguetes', 1, 1
) t
JOIN producto p ON p.Nombre = t.Nombre;

SET @seed := IF((
    SELECT COUNT(*) FROM detalleventa d
    JOIN tmp_plan tp ON tp.IdProducto = d.IdProducto
) < 50, 0, 1);

DROP PROCEDURE IF EXISTS sp_seed_ventas_demo;

DELIMITER $$

CREATE PROCEDURE sp_seed_ventas_demo()
BEGIN
    DECLARE done INT DEFAULT 0;
    DECLARE vIdProducto INT;
    DECLARE vUnidades INT;
    DECLARE vVeces INT;
    DECLARE vPrecio DECIMAL(10,2);
    DECLARE i INT;
    DECLARE dias INT;
    DECLARE vFecha DATETIME;
    DECLARE vVenta INT;
    DECLARE vCliente INT;
    DECLARE vNumClientes INT;
    DECLARE vOffset INT;

    DECLARE cur CURSOR FOR
        SELECT IdProducto, UnidadesPorVenta, VecesPorSemana, Precio
        FROM tmp_plan;

    DECLARE CONTINUE HANDLER FOR NOT FOUND SET done = 1;

    -- Los clientes de prueba arrancan en 101: no se asume que existan 1..4.
    SELECT COUNT(*) INTO vNumClientes FROM cliente;

    OPEN cur;

    read_loop: LOOP
        FETCH cur INTO vIdProducto, vUnidades, vVeces, vPrecio;

        IF done = 1 THEN
            LEAVE read_loop;
        END IF;

        SET i = 0;

        WHILE i < vVeces * 8 DO
            SET dias = FLOOR(i * 7 / vVeces);
            SET vFecha = TIMESTAMP(
                DATE_SUB(CURDATE(), INTERVAL dias DAY),
                SEC_TO_TIME(36000 + (i % 10) * 2700)
            );
            SET vCliente = NULL;
            IF vNumClientes > 0 THEN
                SET vOffset = i % vNumClientes;
                SELECT IdCliente INTO vCliente FROM cliente
                ORDER BY IdCliente LIMIT vOffset, 1;
            END IF;
            SET done = 0;

            INSERT INTO venta (Fecha, Total, IdCliente)
            VALUES (vFecha, 0, vCliente);

            SET vVenta = LAST_INSERT_ID();

            INSERT INTO detalleventa
                (IdVenta, IdProducto, Cantidad, PrecioVenta, Subtotal)
            VALUES
                (vVenta, vIdProducto, vUnidades, vPrecio, vUnidades * vPrecio);

            UPDATE venta
            SET Total = vUnidades * vPrecio
            WHERE IdVenta = vVenta;

            SET i = i + 1;
        END WHILE;
    END LOOP;

    CLOSE cur;
END$$

DELIMITER ;

SET @sql := IF(@seed = 0,
    'CALL sp_seed_ventas_demo()',
    'SELECT ''El historial de ventas ya existe: no se sembraron datos demo.'' AS info');
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

DROP PROCEDURE IF EXISTS sp_seed_ventas_demo;

SET SQL_SAFE_UPDATES = @old_safe_updates;

-- 8. Resumen final
SELECT
    (SELECT COUNT(*) FROM producto) AS productos,
    (SELECT COUNT(*) FROM categoriaproducto) AS categorias,
    (SELECT COUNT(*) FROM proveedor) AS proveedores,
    (SELECT COUNT(*) FROM venta) AS ventas;
