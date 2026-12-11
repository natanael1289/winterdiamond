-- ============================================================
--  TRAMANA - BASE COMPLETA (esquema + todos los datos)
--
--  Generado desde la base `veterinaria2` con todos sus datos
--  actuales: clientes, mascotas, turnos, consultas, recetas,
--  vacunaciones, servicios, gastos, ventas, pagos, usuarios,
--  empleados y catalogos completos.
--
--  El archivo crea y usa la base `veterinaria2_limpia`.
--  NO altera ni borra `veterinaria2`.
--
--  Uso:
--    mysql -u root -p --default-character-set=utf8mb4 < tramana_base_completa.sql
--  o abrirlo en MySQL Workbench y ejecutarlo completo.
--
--  Si queres restaurar sobre otro nombre, cambia las dos lineas
--  `CREATE DATABASE` y `USE` al inicio del volcado.
-- ============================================================

-- MySQL dump 10.13  Distrib 9.7.0, for Win64 (x86_64)
--
-- Host: 127.0.0.1    Database: veterinaria2_limpia
-- ------------------------------------------------------
-- Server version	9.7.0

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8mb4 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Current Database: `veterinaria2_limpia`
--

CREATE DATABASE /*!32312 IF NOT EXISTS*/ `veterinaria2_limpia` /*!40100 DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci */ /*!80016 DEFAULT ENCRYPTION='N' */;

USE `veterinaria2_limpia`;

--
-- Table structure for table `__efmigrationshistory`
--

DROP TABLE IF EXISTS `__efmigrationshistory`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `__efmigrationshistory` (
  `MigrationId` varchar(150) NOT NULL,
  `ProductVersion` varchar(32) NOT NULL,
  PRIMARY KEY (`MigrationId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `__efmigrationshistory`
--

LOCK TABLES `__efmigrationshistory` WRITE;
/*!40000 ALTER TABLE `__efmigrationshistory` DISABLE KEYS */;
INSERT INTO `__efmigrationshistory` VALUES ('20261110172900_Initial','10.0.12'),('20261110181909_AgregarImagenMascota','10.0.12'),('20261123174744_EliminarStockMinimoProducto','10.0.12'),('20261125183258_CambiarVacunacion','10.0.12'),('20261128125232_AgregarImagenProducto','10.0.12'),('20261128194326_EliminarEmpleadoVenta','10.0.12'),('20261129001155_SacarIdempCompra','10.0.12'),('20261205115753_AgregarCargo','10.0.12'),('20261207234138_IntegracionMercadoPago','10.0.12');
/*!40000 ALTER TABLE `__efmigrationshistory` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `cargo`
--

DROP TABLE IF EXISTS `cargo`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `cargo` (
  `IdCargo` int NOT NULL AUTO_INCREMENT,
  `Nombre` varchar(50) NOT NULL,
  `Descripcion` varchar(250) DEFAULT NULL,
  `Activo` tinyint(1) NOT NULL DEFAULT '1',
  PRIMARY KEY (`IdCargo`),
  UNIQUE KEY `Nombre` (`Nombre`)
) ENGINE=InnoDB AUTO_INCREMENT=10 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `cargo`
--

LOCK TABLES `cargo` WRITE;
/*!40000 ALTER TABLE `cargo` DISABLE KEYS */;
INSERT INTO `cargo` VALUES (1,'Veterinario',NULL,1),(2,'Recepcionista',NULL,1),(3,'Auxiliar veterinario',NULL,1),(4,'Peluquero canino',NULL,1),(5,'Administrativo',NULL,1),(6,'Encargado de stock',NULL,1),(7,'Vendedor',NULL,1),(8,'Personal de limpieza',NULL,1),(9,'Gerente',NULL,1);
/*!40000 ALTER TABLE `cargo` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `carrito`
--

DROP TABLE IF EXISTS `carrito`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `carrito` (
  `IdCarrito` int NOT NULL AUTO_INCREMENT,
  `IdCliente` int NOT NULL,
  `FechaCreacion` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`IdCarrito`),
  UNIQUE KEY `IdCliente` (`IdCliente`),
  CONSTRAINT `FK_Carrito_Cliente` FOREIGN KEY (`IdCliente`) REFERENCES `cliente` (`IdCliente`)
) ENGINE=InnoDB AUTO_INCREMENT=2 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `carrito`
--

LOCK TABLES `carrito` WRITE;
/*!40000 ALTER TABLE `carrito` DISABLE KEYS */;
INSERT INTO `carrito` VALUES (1,1,'2026-12-02 21:18:08');
/*!40000 ALTER TABLE `carrito` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `categoriaproducto`
--

DROP TABLE IF EXISTS `categoriaproducto`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `categoriaproducto` (
  `IdCategoria` int NOT NULL AUTO_INCREMENT,
  `Nombre` varchar(100) NOT NULL,
  `Descripcion` varchar(300) DEFAULT NULL,
  PRIMARY KEY (`IdCategoria`)
) ENGINE=InnoDB AUTO_INCREMENT=7 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `categoriaproducto`
--

LOCK TABLES `categoriaproducto` WRITE;
/*!40000 ALTER TABLE `categoriaproducto` DISABLE KEYS */;
INSERT INTO `categoriaproducto` VALUES (1,'Alimentos Premium','Productos que suministra:\n- Alimentos para perros y gatos.\n- Juguetes y accesorios para mascotas.\n- Collares, correas y arneses.\n- Productos de higiene animal.\n- Camas y comederos.\n- Suplementos nutricionales.'),(2,'Juguetes','Juego de Juguetes para Masticar de Goma Trenzados con Nudos '),(3,'Bocadillos para Perros Adultos','Orejas de vaca para perros adultos'),(4,'Higiene y cuidado','Shampoos, antipulgas, arena sanitaria y cuidado diario.'),(5,'Accesorios','Collares, correas, camas, comederos y transportadoras.'),(6,'Salud y suplementos','Antipulgas, vitaminas y suplementos nutricionales.');
/*!40000 ALTER TABLE `categoriaproducto` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `cliente`
--

DROP TABLE IF EXISTS `cliente`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `cliente` (
  `IdCliente` int NOT NULL AUTO_INCREMENT,
  `Nombre` varchar(100) NOT NULL,
  `SegundoNombre` varchar(100) DEFAULT NULL,
  `Apellido` varchar(100) NOT NULL,
  `SegundoApellido` varchar(100) DEFAULT NULL,
  `Documento` varchar(20) DEFAULT NULL,
  `Telefono` varchar(30) NOT NULL,
  `Mail` varchar(150) DEFAULT NULL,
  `Direccion` varchar(200) DEFAULT NULL,
  `Puntos` int NOT NULL,
  PRIMARY KEY (`IdCliente`),
  UNIQUE KEY `Documento` (`Documento`)
) ENGINE=InnoDB AUTO_INCREMENT=20 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `cliente`
--

LOCK TABLES `cliente` WRITE;
/*!40000 ALTER TABLE `cliente` DISABLE KEYS */;
INSERT INTO `cliente` VALUES (1,'Agustina','Agustina','Travers','Mar','4589785-5','45865588','agustina-123@gmail.com','Minas 1259',0),(2,'Natanael',NULL,'Cabrera',NULL,'5896775-6','45869656','natanaelc123@gmail.com','18 de Julio 2158',0),(3,'Natanael',NULL,'Cabrera',NULL,NULL,'45869858','natanaelc@gmail.com',NULL,0),(4,'Ana ','Maria','Gutierrez',NULL,'1222333-4','45862222',NULL,NULL,0),(5,'Luciano','Andrés','Pereyra','Sosa','4231876-8','099400022','luciano.pereyra@gmail.com','Av. 8 de Octubre 2134',12),(6,'Valentina','Belén','Olivera','Acosta','3982451-0','099400023','valentina.olivera@gmail.com','Bvar. Batlle 789',30),(7,'Matías','Daniel','Cabrera','Silva','4517362-4','099400024','matias.cabrera@gmail.com','Calle 12 890',18),(8,'Julieta','Noel','Sosa','Fernández','4075928-7','099400025','julieta.sosa@gmail.com','Av. Brasil 2345',41),(9,'Ignacio','Javier','Vázquez','Pereira','4691384-9','099400026','ignacio.vazquez@gmail.com','Rivera 678',9),(10,'Camila','Victoria','Rocha','Núñez','3826740-8','099400027','camila.rocha@gmail.com','Av. Bolivia 3456',27),(11,'Federico','Andrés','Silva','Techera','4452619-5','099400028','federico.silva@gmail.com','Colonia 789',15),(12,'Agustina','María','Núñez','Cabrera','4198037-6','099400029','agustina.nunez@gmail.com','Av. Libertador 4567',52),(13,'Brian','Martín','Techera','Olivera','4763512-7','099400030','brian.techera@gmail.com','Maldonado 890',21),(14,'Lucía','Alejandra','Fernández','Giménez','3937286-8','099400031','lucia.fernandez@gmail.com','Av. Rivera 5678',33),(15,'Nicolás','Andrés','Ramírez','Castro','4285491-8','099400032','nicolas.ramirez@gmail.com','Av. Garibaldi 1234',7),(16,'Florencia','Belén','Castro','Píriz','4610873-7','099400033','florencia.castro@gmail.com','Bvar. España 567',24),(17,'Diego','Martín','Moreira','Techera','4059127-7','099400034','diego.moreira@gmail.com','Calle 15 432',38),(18,'Romina','Alejandra','Acosta','Silva','4473965-5','099400035','romina.acosta@gmail.com','Av. Italia 3456',16),(19,'Emiliano','Javier','Píriz','Duarte','4156278-4','099400036','emiliano.piriz@gmail.com','Av. 18 de Julio 2100',29);
/*!40000 ALTER TABLE `cliente` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `compra`
--

DROP TABLE IF EXISTS `compra`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `compra` (
  `IdCompra` int NOT NULL AUTO_INCREMENT,
  `Fecha` date NOT NULL,
  `Total` decimal(10,2) NOT NULL,
  `IdProveedor` int NOT NULL,
  PRIMARY KEY (`IdCompra`),
  KEY `FK_Compra_Proveedor` (`IdProveedor`),
  CONSTRAINT `FK_Compra_Proveedor` FOREIGN KEY (`IdProveedor`) REFERENCES `proveedor` (`IdProveedor`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `compra`
--

LOCK TABLES `compra` WRITE;
/*!40000 ALTER TABLE `compra` DISABLE KEYS */;
INSERT INTO `compra` VALUES (1,'2026-12-02',146500.00,1);
/*!40000 ALTER TABLE `compra` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `consulta`
--

DROP TABLE IF EXISTS `consulta`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `consulta` (
  `IdConsulta` int NOT NULL AUTO_INCREMENT,
  `Fecha` date NOT NULL,
  `Motivo` varchar(300) DEFAULT NULL,
  `Diagnostico` varchar(500) DEFAULT NULL,
  `Tratamiento` varchar(500) DEFAULT NULL,
  `Observaciones` varchar(500) DEFAULT NULL,
  `Precio` decimal(10,2) NOT NULL,
  `IdMascota` int NOT NULL,
  `IdVeterinario` int NOT NULL,
  `IdTipoConsulta` int NOT NULL,
  `IdTurno` int DEFAULT NULL,
  PRIMARY KEY (`IdConsulta`),
  KEY `FK_Consulta_Mascota` (`IdMascota`),
  KEY `FK_Consulta_TipoConsulta` (`IdTipoConsulta`),
  KEY `FK_Consulta_Turno` (`IdTurno`),
  KEY `FK_Consulta_Veterinario` (`IdVeterinario`),
  CONSTRAINT `FK_Consulta_Mascota` FOREIGN KEY (`IdMascota`) REFERENCES `mascota` (`IdMascota`),
  CONSTRAINT `FK_Consulta_TipoConsulta` FOREIGN KEY (`IdTipoConsulta`) REFERENCES `tipoconsulta` (`IdTipoConsulta`),
  CONSTRAINT `FK_Consulta_Turno` FOREIGN KEY (`IdTurno`) REFERENCES `turno` (`IdTurno`),
  CONSTRAINT `FK_Consulta_Veterinario` FOREIGN KEY (`IdVeterinario`) REFERENCES `veterinario` (`IdEmpleado`)
) ENGINE=InnoDB AUTO_INCREMENT=18 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `consulta`
--

LOCK TABLES `consulta` WRITE;
/*!40000 ALTER TABLE `consulta` DISABLE KEYS */;
INSERT INTO `consulta` VALUES (1,'2026-12-02','Peso de lola','sd','sd','sd',900.00,1,1,1,NULL),(2,'2026-12-03','piel roja',NULL,NULL,NULL,1200.00,1,1,4,NULL),(3,'2026-12-10','Control general','Braquicéfalo estable; sin signos respiratorios.','Evitar calor extremo y ejercicio intenso.','Tutor recibe pautas de cuidado.',900.00,16,4,1,NULL),(4,'2026-12-05','Control general','Estado general saludable; muy activa.','Mantener ejercicio y control anual.','Sin hallazgos relevantes.',900.00,10,1,1,13),(5,'2026-11-21','Control de peso','Peso adecuado; condición corporal ideal.','Mantener alimentación y ejercicio diario.','Sin novedades al examen físico.',900.00,4,7,1,NULL),(6,'2026-12-09','Control de peso','Peso estable; condición corporal ideal.','Mantener alimentación y control trimestral.','Sin novedades.',600.00,15,1,3,NULL),(7,'2026-11-28','Control general','Estado general saludable.','Refuerzo de vacunas y control anual.','Tutor refiere buen apetito y actividad normal.',600.00,7,1,3,NULL),(8,'2026-12-08','Piel y pelaje','Dermatitis seborreica leve.','Shampoo hipoalergénico y cepillado diario.','Mejoría parcial con el tratamiento previo.',1200.00,13,4,4,NULL),(9,'2026-11-18','Picazón y caída de pelo','Dermatitis alérgica leve por pulgas.','Baño medicado semanal y antipulgas mensual.','Tutor refiere mejoría desde el primer baño.',1200.00,3,4,4,NULL),(10,'2026-11-24','Asesoramiento nutricional','Sobrepeso leve.','Dieta para gatos esterilizados y control de porciones.','Se entrega plan alimenticio.',1000.00,5,1,5,NULL),(11,'2026-12-01','Cojera del tren posterior','Displasia de cadera leve.','Suplemento articular y fisioterapia suave.','Radiografía compatible con displasia leve.',1500.00,8,4,7,11),(12,'2026-11-15','Cojera al caminar','Esguince leve de la pata trasera derecha.','Reposo relativo por 7 días y antiinflamatorio suave.','Mejoría progresiva; control en 10 días.',1500.00,2,1,7,NULL),(13,'2026-12-03','Ojos llorosos','Conjuntivitis leve.','Limpieza ocular y gotas antiinflamatorias.','Se recomienda control en 15 días.',1300.00,9,7,9,12),(14,'2026-11-26','Control cardiológico','Soplo leve funcional sin signos de insuficiencia.','Control anual y evitar calor extremo.','Se recomienda ecocardiografía en 6 meses.',2100.00,6,4,10,NULL),(15,'2026-12-07','Control geriátrico','Adulto mayor con desgaste articular leve.','Suplemento articular y control semestral.','Se solicita hemograma de control.',1100.00,12,1,12,NULL),(16,'2026-12-06','Conducta territorial','Conducta normal para la raza; estrés ambiental leve.','Enriquecimiento ambiental y feromonas.','Se sugiere control en 30 días.',1400.00,11,4,13,NULL),(17,'2026-12-09','Evaluación prequirúrgica','Apto para cirugía; estudios dentro de parámetros.','Ayuno y preparación prequirúrgica.','Se coordina castración para la próxima semana.',1700.00,14,7,15,NULL);
/*!40000 ALTER TABLE `consulta` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `contratacion`
--

DROP TABLE IF EXISTS `contratacion`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `contratacion` (
  `IdContratacion` int NOT NULL AUTO_INCREMENT,
  `IdEmpleado` int NOT NULL,
  `FechaInicio` date NOT NULL,
  `FechaFin` date DEFAULT NULL,
  `Sueldo` decimal(10,2) NOT NULL,
  `TipoContrato` varchar(50) NOT NULL,
  PRIMARY KEY (`IdContratacion`),
  KEY `FK_Contratacion_Empleado` (`IdEmpleado`),
  CONSTRAINT `FK_Contratacion_Empleado` FOREIGN KEY (`IdEmpleado`) REFERENCES `empleado` (`IdEmpleado`)
) ENGINE=InnoDB AUTO_INCREMENT=3 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `contratacion`
--

LOCK TABLES `contratacion` WRITE;
/*!40000 ALTER TABLE `contratacion` DISABLE KEYS */;
INSERT INTO `contratacion` VALUES (1,3,'2026-12-07','2028-06-07',33538.00,'Full Time'),(2,5,'2026-12-10',NULL,336968.00,'Full Time');
/*!40000 ALTER TABLE `contratacion` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `detallecarrito`
--

DROP TABLE IF EXISTS `detallecarrito`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `detallecarrito` (
  `IdDetalleCarrito` int NOT NULL AUTO_INCREMENT,
  `IdCarrito` int NOT NULL,
  `IdProducto` int NOT NULL,
  `Cantidad` int NOT NULL DEFAULT '1',
  PRIMARY KEY (`IdDetalleCarrito`),
  UNIQUE KEY `UQ_DetalleCarrito` (`IdCarrito`,`IdProducto`),
  KEY `FK_DetalleCarrito_Producto` (`IdProducto`),
  CONSTRAINT `FK_DetalleCarrito_Carrito` FOREIGN KEY (`IdCarrito`) REFERENCES `carrito` (`IdCarrito`),
  CONSTRAINT `FK_DetalleCarrito_Producto` FOREIGN KEY (`IdProducto`) REFERENCES `producto` (`IdProducto`)
) ENGINE=InnoDB AUTO_INCREMENT=10 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `detallecarrito`
--

LOCK TABLES `detallecarrito` WRITE;
/*!40000 ALTER TABLE `detallecarrito` DISABLE KEYS */;
/*!40000 ALTER TABLE `detallecarrito` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `detallecompra`
--

DROP TABLE IF EXISTS `detallecompra`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `detallecompra` (
  `IdDetalleCompra` int NOT NULL AUTO_INCREMENT,
  `IdCompra` int NOT NULL,
  `IdProducto` int NOT NULL,
  `Cantidad` int NOT NULL,
  `PrecioCompra` decimal(10,2) NOT NULL,
  `Subtotal` decimal(10,2) NOT NULL,
  PRIMARY KEY (`IdDetalleCompra`),
  KEY `FK_DetalleCompra_Compra` (`IdCompra`),
  KEY `FK_DetalleCompra_Producto` (`IdProducto`),
  CONSTRAINT `FK_DetalleCompra_Compra` FOREIGN KEY (`IdCompra`) REFERENCES `compra` (`IdCompra`),
  CONSTRAINT `FK_DetalleCompra_Producto` FOREIGN KEY (`IdProducto`) REFERENCES `producto` (`IdProducto`)
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `detallecompra`
--

LOCK TABLES `detallecompra` WRITE;
/*!40000 ALTER TABLE `detallecompra` DISABLE KEYS */;
INSERT INTO `detallecompra` VALUES (1,1,1,100,990.00,99000.00),(2,1,2,950,50.00,47500.00);
/*!40000 ALTER TABLE `detallecompra` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `detallereceta`
--

DROP TABLE IF EXISTS `detallereceta`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `detallereceta` (
  `IdDetalleReceta` int NOT NULL AUTO_INCREMENT,
  `IdReceta` int NOT NULL,
  `IdProducto` int NOT NULL,
  `Cantidad` int NOT NULL,
  `Dosis` varchar(100) DEFAULT NULL,
  `Frecuencia` varchar(100) DEFAULT NULL,
  `Duracion` varchar(100) DEFAULT NULL,
  PRIMARY KEY (`IdDetalleReceta`),
  KEY `FK_DetalleReceta_Producto` (`IdProducto`),
  KEY `FK_DetalleReceta_Receta` (`IdReceta`),
  CONSTRAINT `FK_DetalleReceta_Producto` FOREIGN KEY (`IdProducto`) REFERENCES `producto` (`IdProducto`),
  CONSTRAINT `FK_DetalleReceta_Receta` FOREIGN KEY (`IdReceta`) REFERENCES `receta` (`IdReceta`)
) ENGINE=InnoDB AUTO_INCREMENT=32 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `detallereceta`
--

LOCK TABLES `detallereceta` WRITE;
/*!40000 ALTER TABLE `detallereceta` DISABLE KEYS */;
INSERT INTO `detallereceta` VALUES (1,11,4,1,'Alimento diario','2 veces por día','30 días'),(2,5,4,1,'Alimento diario','2 veces por día','30 días'),(3,16,6,1,'Alimento diario','2 veces por día','30 días'),(4,8,6,1,'Alimento diario','2 veces por día','30 días'),(5,6,7,1,'Alimento diario','2 veces por día','60 días'),(6,12,12,1,'1 unidad','Uso diario','30 días'),(7,17,15,1,'1 unidad','Cada 24 horas','15 días'),(8,14,17,1,'Aplicar sobre pelaje húmedo','Cada 7 días','4 semanas'),(9,4,17,1,'Aplicar sobre pelaje húmedo','Cada 7 días','4 semanas'),(10,4,18,1,'Baño con jabón','Cada 7 días','3 semanas'),(11,10,21,1,'1 toallita','Cada 12 horas','15 días'),(12,13,29,1,'1 comprimido','Cada 24 horas','60 días'),(13,9,29,1,'1 comprimido','Cada 24 horas','30 días'),(14,7,29,1,'1 comprimido','Cada 24 horas','30 días'),(15,3,29,1,'1 comprimido','Cada 24 horas','30 días'),(16,15,30,1,'5 ml','Cada 24 horas','30 días');
/*!40000 ALTER TABLE `detallereceta` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `detalleventa`
--

DROP TABLE IF EXISTS `detalleventa`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `detalleventa` (
  `IdDetalleVenta` int NOT NULL AUTO_INCREMENT,
  `IdVenta` int NOT NULL,
  `IdProducto` int NOT NULL,
  `Cantidad` int NOT NULL,
  `PrecioVenta` decimal(10,2) NOT NULL,
  `Subtotal` decimal(10,2) NOT NULL,
  PRIMARY KEY (`IdDetalleVenta`),
  KEY `FK_DetalleVenta_Producto` (`IdProducto`),
  KEY `FK_DetalleVenta_Venta` (`IdVenta`),
  CONSTRAINT `FK_DetalleVenta_Producto` FOREIGN KEY (`IdProducto`) REFERENCES `producto` (`IdProducto`),
  CONSTRAINT `FK_DetalleVenta_Venta` FOREIGN KEY (`IdVenta`) REFERENCES `venta` (`IdVenta`)
) ENGINE=InnoDB AUTO_INCREMENT=614 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `detalleventa`
--

LOCK TABLES `detalleventa` WRITE;
/*!40000 ALTER TABLE `detalleventa` DISABLE KEYS */;
INSERT INTO `detalleventa` VALUES (1,1,1,10,1599.00,15990.00),(2,1,2,50,250.00,12500.00),(3,2,3,1,50.00,50.00),(4,3,3,1,50.00,50.00),(5,4,3,1,50.00,50.00),(6,5,1,1,1599.00,1599.00),(7,6,1,1,1599.00,1599.00),(8,7,1,1,1599.00,1599.00),(9,8,1,1,1599.00,1599.00),(10,9,1,1,1599.00,1599.00),(11,10,1,1,1599.00,1599.00),(12,11,1,1,1599.00,1599.00),(13,12,1,1,1599.00,1599.00),(14,13,1,1,1599.00,1599.00),(15,14,1,1,1599.00,1599.00),(16,15,1,1,1599.00,1599.00),(17,16,1,1,1599.00,1599.00),(18,17,1,1,1599.00,1599.00),(19,18,1,1,1599.00,1599.00),(20,19,1,1,1599.00,1599.00),(21,20,1,1,1599.00,1599.00),(22,21,1,1,1599.00,1599.00),(23,22,1,1,1599.00,1599.00),(24,23,1,1,1599.00,1599.00),(25,24,1,1,1599.00,1599.00),(26,25,1,1,1599.00,1599.00),(27,26,1,1,1599.00,1599.00),(28,27,1,1,1599.00,1599.00),(29,28,1,1,1599.00,1599.00),(30,29,1,1,1599.00,1599.00),(31,30,1,1,1599.00,1599.00),(32,31,1,1,1599.00,1599.00),(33,32,1,1,1599.00,1599.00),(34,33,1,1,1599.00,1599.00),(35,34,1,1,1599.00,1599.00),(36,35,1,1,1599.00,1599.00),(37,36,1,1,1599.00,1599.00),(38,37,1,1,1599.00,1599.00),(39,38,1,1,1599.00,1599.00),(40,39,1,1,1599.00,1599.00),(41,40,1,1,1599.00,1599.00),(42,41,1,1,1599.00,1599.00),(43,42,1,1,1599.00,1599.00),(44,43,1,1,1599.00,1599.00),(45,44,1,1,1599.00,1599.00),(46,45,1,1,1599.00,1599.00),(47,46,1,1,1599.00,1599.00),(48,47,1,1,1599.00,1599.00),(49,48,1,1,1599.00,1599.00),(50,49,1,1,1599.00,1599.00),(51,50,1,1,1599.00,1599.00),(52,51,1,1,1599.00,1599.00),(53,52,1,1,1599.00,1599.00),(54,53,1,1,1599.00,1599.00),(55,54,1,1,1599.00,1599.00),(56,55,1,1,1599.00,1599.00),(57,56,1,1,1599.00,1599.00),(58,57,1,1,1599.00,1599.00),(59,58,1,1,1599.00,1599.00),(60,59,1,1,1599.00,1599.00),(61,60,1,1,1599.00,1599.00),(62,61,2,1,250.00,250.00),(63,62,2,1,250.00,250.00),(64,63,2,1,250.00,250.00),(65,64,2,1,250.00,250.00),(66,65,2,1,250.00,250.00),(67,66,2,1,250.00,250.00),(68,67,2,1,250.00,250.00),(69,68,2,1,250.00,250.00),(70,69,3,1,50.00,50.00),(71,70,3,1,50.00,50.00),(72,71,3,1,50.00,50.00),(73,72,3,1,50.00,50.00),(74,73,3,1,50.00,50.00),(75,74,3,1,50.00,50.00),(76,75,3,1,50.00,50.00),(77,76,3,1,50.00,50.00),(78,77,3,1,50.00,50.00),(79,78,3,1,50.00,50.00),(80,79,3,1,50.00,50.00),(81,80,3,1,50.00,50.00),(82,81,3,1,50.00,50.00),(83,82,3,1,50.00,50.00),(84,83,3,1,50.00,50.00),(85,84,3,1,50.00,50.00),(86,85,3,1,50.00,50.00),(87,86,3,1,50.00,50.00),(88,87,3,1,50.00,50.00),(89,88,3,1,50.00,50.00),(90,89,3,1,50.00,50.00),(91,90,3,1,50.00,50.00),(92,91,3,1,50.00,50.00),(93,92,3,1,50.00,50.00),(94,93,3,1,50.00,50.00),(95,94,3,1,50.00,50.00),(96,95,3,1,50.00,50.00),(97,96,3,1,50.00,50.00),(98,97,3,1,50.00,50.00),(99,98,3,1,50.00,50.00),(100,99,3,1,50.00,50.00),(101,100,3,1,50.00,50.00),(102,101,3,1,50.00,50.00),(103,102,3,1,50.00,50.00),(104,103,3,1,50.00,50.00),(105,104,3,1,50.00,50.00),(106,105,3,1,50.00,50.00),(107,106,3,1,50.00,50.00),(108,107,3,1,50.00,50.00),(109,108,3,1,50.00,50.00),(110,109,3,1,50.00,50.00),(111,110,3,1,50.00,50.00),(112,111,3,1,50.00,50.00),(113,112,3,1,50.00,50.00),(114,113,3,1,50.00,50.00),(115,114,3,1,50.00,50.00),(116,115,3,1,50.00,50.00),(117,116,3,1,50.00,50.00),(118,117,3,1,50.00,50.00),(119,118,3,1,50.00,50.00),(120,119,3,1,50.00,50.00),(121,120,3,1,50.00,50.00),(122,121,3,1,50.00,50.00),(123,122,3,1,50.00,50.00),(124,123,3,1,50.00,50.00),(125,124,3,1,50.00,50.00),(126,125,4,3,2190.00,6570.00),(127,126,4,3,2190.00,6570.00),(128,127,4,3,2190.00,6570.00),(129,128,4,3,2190.00,6570.00),(130,129,4,3,2190.00,6570.00),(131,130,4,3,2190.00,6570.00),(132,131,4,3,2190.00,6570.00),(133,132,4,3,2190.00,6570.00),(134,133,4,3,2190.00,6570.00),(135,134,4,3,2190.00,6570.00),(136,135,4,3,2190.00,6570.00),(137,136,4,3,2190.00,6570.00),(138,137,4,3,2190.00,6570.00),(139,138,4,3,2190.00,6570.00),(140,139,4,3,2190.00,6570.00),(141,140,4,3,2190.00,6570.00),(142,141,4,3,2190.00,6570.00),(143,142,4,3,2190.00,6570.00),(144,143,4,3,2190.00,6570.00),(145,144,4,3,2190.00,6570.00),(146,145,4,3,2190.00,6570.00),(147,146,4,3,2190.00,6570.00),(148,147,4,3,2190.00,6570.00),(149,148,4,3,2190.00,6570.00),(150,149,4,3,2190.00,6570.00),(151,150,4,3,2190.00,6570.00),(152,151,4,3,2190.00,6570.00),(153,152,4,3,2190.00,6570.00),(154,153,4,3,2190.00,6570.00),(155,154,4,3,2190.00,6570.00),(156,155,4,3,2190.00,6570.00),(157,156,4,3,2190.00,6570.00),(158,157,4,3,2190.00,6570.00),(159,158,4,3,2190.00,6570.00),(160,159,4,3,2190.00,6570.00),(161,160,4,3,2190.00,6570.00),(162,161,4,3,2190.00,6570.00),(163,162,4,3,2190.00,6570.00),(164,163,4,3,2190.00,6570.00),(165,164,4,3,2190.00,6570.00),(166,165,4,3,2190.00,6570.00),(167,166,4,3,2190.00,6570.00),(168,167,4,3,2190.00,6570.00),(169,168,4,3,2190.00,6570.00),(170,169,4,3,2190.00,6570.00),(171,170,4,3,2190.00,6570.00),(172,171,4,3,2190.00,6570.00),(173,172,4,3,2190.00,6570.00),(174,173,4,3,2190.00,6570.00),(175,174,4,3,2190.00,6570.00),(176,175,4,3,2190.00,6570.00),(177,176,4,3,2190.00,6570.00),(178,177,4,3,2190.00,6570.00),(179,178,4,3,2190.00,6570.00),(180,179,4,3,2190.00,6570.00),(181,180,4,3,2190.00,6570.00),(182,181,5,2,1790.00,3580.00),(183,182,5,2,1790.00,3580.00),(184,183,5,2,1790.00,3580.00),(185,184,5,2,1790.00,3580.00),(186,185,5,2,1790.00,3580.00),(187,186,5,2,1790.00,3580.00),(188,187,5,2,1790.00,3580.00),(189,188,5,2,1790.00,3580.00),(190,189,5,2,1790.00,3580.00),(191,190,5,2,1790.00,3580.00),(192,191,5,2,1790.00,3580.00),(193,192,5,2,1790.00,3580.00),(194,193,5,2,1790.00,3580.00),(195,194,5,2,1790.00,3580.00),(196,195,5,2,1790.00,3580.00),(197,196,5,2,1790.00,3580.00),(198,197,5,2,1790.00,3580.00),(199,198,5,2,1790.00,3580.00),(200,199,5,2,1790.00,3580.00),(201,200,5,2,1790.00,3580.00),(202,201,5,2,1790.00,3580.00),(203,202,5,2,1790.00,3580.00),(204,203,5,2,1790.00,3580.00),(205,204,5,2,1790.00,3580.00),(206,205,6,1,1950.00,1950.00),(207,206,6,1,1950.00,1950.00),(208,207,6,1,1950.00,1950.00),(209,208,6,1,1950.00,1950.00),(210,209,6,1,1950.00,1950.00),(211,210,6,1,1950.00,1950.00),(212,211,6,1,1950.00,1950.00),(213,212,6,1,1950.00,1950.00),(214,213,6,1,1950.00,1950.00),(215,214,6,1,1950.00,1950.00),(216,215,6,1,1950.00,1950.00),(217,216,6,1,1950.00,1950.00),(218,217,6,1,1950.00,1950.00),(219,218,6,1,1950.00,1950.00),(220,219,6,1,1950.00,1950.00),(221,220,6,1,1950.00,1950.00),(222,221,6,1,1950.00,1950.00),(223,222,6,1,1950.00,1950.00),(224,223,6,1,1950.00,1950.00),(225,224,6,1,1950.00,1950.00),(226,225,6,1,1950.00,1950.00),(227,226,6,1,1950.00,1950.00),(228,227,6,1,1950.00,1950.00),(229,228,6,1,1950.00,1950.00),(230,229,6,1,1950.00,1950.00),(231,230,6,1,1950.00,1950.00),(232,231,6,1,1950.00,1950.00),(233,232,6,1,1950.00,1950.00),(234,233,6,1,1950.00,1950.00),(235,234,6,1,1950.00,1950.00),(236,235,6,1,1950.00,1950.00),(237,236,6,1,1950.00,1950.00),(238,237,6,1,1950.00,1950.00),(239,238,6,1,1950.00,1950.00),(240,239,6,1,1950.00,1950.00),(241,240,6,1,1950.00,1950.00),(242,241,6,1,1950.00,1950.00),(243,242,6,1,1950.00,1950.00),(244,243,6,1,1950.00,1950.00),(245,244,6,1,1950.00,1950.00),(246,245,8,2,160.00,320.00),(247,246,8,2,160.00,320.00),(248,247,8,2,160.00,320.00),(249,248,8,2,160.00,320.00),(250,249,8,2,160.00,320.00),(251,250,8,2,160.00,320.00),(252,251,8,2,160.00,320.00),(253,252,8,2,160.00,320.00),(254,253,8,2,160.00,320.00),(255,254,8,2,160.00,320.00),(256,255,8,2,160.00,320.00),(257,256,8,2,160.00,320.00),(258,257,8,2,160.00,320.00),(259,258,8,2,160.00,320.00),(260,259,8,2,160.00,320.00),(261,260,8,2,160.00,320.00),(262,261,8,2,160.00,320.00),(263,262,8,2,160.00,320.00),(264,263,8,2,160.00,320.00),(265,264,8,2,160.00,320.00),(266,265,8,2,160.00,320.00),(267,266,8,2,160.00,320.00),(268,267,8,2,160.00,320.00),(269,268,8,2,160.00,320.00),(270,269,8,2,160.00,320.00),(271,270,8,2,160.00,320.00),(272,271,8,2,160.00,320.00),(273,272,8,2,160.00,320.00),(274,273,8,2,160.00,320.00),(275,274,8,2,160.00,320.00),(276,275,8,2,160.00,320.00),(277,276,8,2,160.00,320.00),(278,277,9,1,1490.00,1490.00),(279,278,9,1,1490.00,1490.00),(280,279,9,1,1490.00,1490.00),(281,280,9,1,1490.00,1490.00),(282,281,9,1,1490.00,1490.00),(283,282,9,1,1490.00,1490.00),(284,283,9,1,1490.00,1490.00),(285,284,9,1,1490.00,1490.00),(286,285,10,1,260.00,260.00),(287,286,10,1,260.00,260.00),(288,287,10,1,260.00,260.00),(289,288,10,1,260.00,260.00),(290,289,10,1,260.00,260.00),(291,290,10,1,260.00,260.00),(292,291,10,1,260.00,260.00),(293,292,10,1,260.00,260.00),(294,293,10,1,260.00,260.00),(295,294,10,1,260.00,260.00),(296,295,10,1,260.00,260.00),(297,296,10,1,260.00,260.00),(298,297,10,1,260.00,260.00),(299,298,10,1,260.00,260.00),(300,299,10,1,260.00,260.00),(301,300,10,1,260.00,260.00),(302,301,10,1,260.00,260.00),(303,302,10,1,260.00,260.00),(304,303,10,1,260.00,260.00),(305,304,10,1,260.00,260.00),(306,305,10,1,260.00,260.00),(307,306,10,1,260.00,260.00),(308,307,10,1,260.00,260.00),(309,308,10,1,260.00,260.00),(310,309,11,1,190.00,190.00),(311,310,11,1,190.00,190.00),(312,311,11,1,190.00,190.00),(313,312,11,1,190.00,190.00),(314,313,11,1,190.00,190.00),(315,314,11,1,190.00,190.00),(316,315,11,1,190.00,190.00),(317,316,11,1,190.00,190.00),(318,317,11,1,190.00,190.00),(319,318,11,1,190.00,190.00),(320,319,11,1,190.00,190.00),(321,320,11,1,190.00,190.00),(322,321,11,1,190.00,190.00),(323,322,11,1,190.00,190.00),(324,323,11,1,190.00,190.00),(325,324,11,1,190.00,190.00),(326,325,12,2,150.00,300.00),(327,326,12,2,150.00,300.00),(328,327,12,2,150.00,300.00),(329,328,12,2,150.00,300.00),(330,329,12,2,150.00,300.00),(331,330,12,2,150.00,300.00),(332,331,12,2,150.00,300.00),(333,332,12,2,150.00,300.00),(334,333,12,2,150.00,300.00),(335,334,12,2,150.00,300.00),(336,335,12,2,150.00,300.00),(337,336,12,2,150.00,300.00),(338,337,12,2,150.00,300.00),(339,338,12,2,150.00,300.00),(340,339,12,2,150.00,300.00),(341,340,12,2,150.00,300.00),(342,341,13,1,790.00,790.00),(343,342,13,1,790.00,790.00),(344,343,13,1,790.00,790.00),(345,344,13,1,790.00,790.00),(346,345,13,1,790.00,790.00),(347,346,13,1,790.00,790.00),(348,347,13,1,790.00,790.00),(349,348,13,1,790.00,790.00),(350,349,14,2,110.00,220.00),(351,350,14,2,110.00,220.00),(352,351,14,2,110.00,220.00),(353,352,14,2,110.00,220.00),(354,353,14,2,110.00,220.00),(355,354,14,2,110.00,220.00),(356,355,14,2,110.00,220.00),(357,356,14,2,110.00,220.00),(358,357,14,2,110.00,220.00),(359,358,14,2,110.00,220.00),(360,359,14,2,110.00,220.00),(361,360,14,2,110.00,220.00),(362,361,14,2,110.00,220.00),(363,362,14,2,110.00,220.00),(364,363,14,2,110.00,220.00),(365,364,14,2,110.00,220.00),(366,365,14,2,110.00,220.00),(367,366,14,2,110.00,220.00),(368,367,14,2,110.00,220.00),(369,368,14,2,110.00,220.00),(370,369,14,2,110.00,220.00),(371,370,14,2,110.00,220.00),(372,371,14,2,110.00,220.00),(373,372,14,2,110.00,220.00),(374,373,15,1,160.00,160.00),(375,374,15,1,160.00,160.00),(376,375,15,1,160.00,160.00),(377,376,15,1,160.00,160.00),(378,377,15,1,160.00,160.00),(379,378,15,1,160.00,160.00),(380,379,15,1,160.00,160.00),(381,380,15,1,160.00,160.00),(382,381,15,1,160.00,160.00),(383,382,15,1,160.00,160.00),(384,383,15,1,160.00,160.00),(385,384,15,1,160.00,160.00),(386,385,15,1,160.00,160.00),(387,386,15,1,160.00,160.00),(388,387,15,1,160.00,160.00),(389,388,15,1,160.00,160.00),(390,389,15,1,160.00,160.00),(391,390,15,1,160.00,160.00),(392,391,15,1,160.00,160.00),(393,392,15,1,160.00,160.00),(394,393,15,1,160.00,160.00),(395,394,15,1,160.00,160.00),(396,395,15,1,160.00,160.00),(397,396,15,1,160.00,160.00),(398,397,15,1,160.00,160.00),(399,398,15,1,160.00,160.00),(400,399,15,1,160.00,160.00),(401,400,15,1,160.00,160.00),(402,401,15,1,160.00,160.00),(403,402,15,1,160.00,160.00),(404,403,15,1,160.00,160.00),(405,404,15,1,160.00,160.00),(406,405,16,1,210.00,210.00),(407,406,16,1,210.00,210.00),(408,407,16,1,210.00,210.00),(409,408,16,1,210.00,210.00),(410,409,16,1,210.00,210.00),(411,410,16,1,210.00,210.00),(412,411,16,1,210.00,210.00),(413,412,16,1,210.00,210.00),(414,413,16,1,210.00,210.00),(415,414,16,1,210.00,210.00),(416,415,16,1,210.00,210.00),(417,416,16,1,210.00,210.00),(418,417,16,1,210.00,210.00),(419,418,16,1,210.00,210.00),(420,419,16,1,210.00,210.00),(421,420,16,1,210.00,210.00),(422,421,16,1,210.00,210.00),(423,422,16,1,210.00,210.00),(424,423,16,1,210.00,210.00),(425,424,16,1,210.00,210.00),(426,425,16,1,210.00,210.00),(427,426,16,1,210.00,210.00),(428,427,16,1,210.00,210.00),(429,428,16,1,210.00,210.00),(430,429,17,1,350.00,350.00),(431,430,17,1,350.00,350.00),(432,431,17,1,350.00,350.00),(433,432,17,1,350.00,350.00),(434,433,17,1,350.00,350.00),(435,434,17,1,350.00,350.00),(436,435,17,1,350.00,350.00),(437,436,17,1,350.00,350.00),(438,437,17,1,350.00,350.00),(439,438,17,1,350.00,350.00),(440,439,17,1,350.00,350.00),(441,440,17,1,350.00,350.00),(442,441,17,1,350.00,350.00),(443,442,17,1,350.00,350.00),(444,443,17,1,350.00,350.00),(445,444,17,1,350.00,350.00),(446,445,18,1,390.00,390.00),(447,446,18,1,390.00,390.00),(448,447,18,1,390.00,390.00),(449,448,18,1,390.00,390.00),(450,449,18,1,390.00,390.00),(451,450,18,1,390.00,390.00),(452,451,18,1,390.00,390.00),(453,452,18,1,390.00,390.00),(454,453,19,1,540.00,540.00),(455,454,19,1,540.00,540.00),(456,455,19,1,540.00,540.00),(457,456,19,1,540.00,540.00),(458,457,19,1,540.00,540.00),(459,458,19,1,540.00,540.00),(460,459,19,1,540.00,540.00),(461,460,19,1,540.00,540.00),(462,461,19,1,540.00,540.00),(463,462,19,1,540.00,540.00),(464,463,19,1,540.00,540.00),(465,464,19,1,540.00,540.00),(466,465,19,1,540.00,540.00),(467,466,19,1,540.00,540.00),(468,467,19,1,540.00,540.00),(469,468,19,1,540.00,540.00),(470,469,19,1,540.00,540.00),(471,470,19,1,540.00,540.00),(472,471,19,1,540.00,540.00),(473,472,19,1,540.00,540.00),(474,473,19,1,540.00,540.00),(475,474,19,1,540.00,540.00),(476,475,19,1,540.00,540.00),(477,476,19,1,540.00,540.00),(478,477,19,1,540.00,540.00),(479,478,19,1,540.00,540.00),(480,479,19,1,540.00,540.00),(481,480,19,1,540.00,540.00),(482,481,19,1,540.00,540.00),(483,482,19,1,540.00,540.00),(484,483,19,1,540.00,540.00),(485,484,19,1,540.00,540.00),(486,485,20,1,320.00,320.00),(487,486,20,1,320.00,320.00),(488,487,20,1,320.00,320.00),(489,488,20,1,320.00,320.00),(490,489,20,1,320.00,320.00),(491,490,20,1,320.00,320.00),(492,491,20,1,320.00,320.00),(493,492,20,1,320.00,320.00),(494,493,21,1,190.00,190.00),(495,494,21,1,190.00,190.00),(496,495,21,1,190.00,190.00),(497,496,21,1,190.00,190.00),(498,497,21,1,190.00,190.00),(499,498,21,1,190.00,190.00),(500,499,21,1,190.00,190.00),(501,500,21,1,190.00,190.00),(502,501,21,1,190.00,190.00),(503,502,21,1,190.00,190.00),(504,503,21,1,190.00,190.00),(505,504,21,1,190.00,190.00),(506,505,21,1,190.00,190.00),(507,506,21,1,190.00,190.00),(508,507,21,1,190.00,190.00),(509,508,21,1,190.00,190.00),(510,509,22,1,290.00,290.00),(511,510,22,1,290.00,290.00),(512,511,22,1,290.00,290.00),(513,512,22,1,290.00,290.00),(514,513,22,1,290.00,290.00),(515,514,22,1,290.00,290.00),(516,515,22,1,290.00,290.00),(517,516,22,1,290.00,290.00),(518,517,23,1,690.00,690.00),(519,518,23,1,690.00,690.00),(520,519,23,1,690.00,690.00),(521,520,23,1,690.00,690.00),(522,521,23,1,690.00,690.00),(523,522,23,1,690.00,690.00),(524,523,23,1,690.00,690.00),(525,524,23,1,690.00,690.00),(526,525,24,1,1490.00,1490.00),(527,526,24,1,1490.00,1490.00),(528,527,24,1,1490.00,1490.00),(529,528,24,1,1490.00,1490.00),(530,529,24,1,1490.00,1490.00),(531,530,24,1,1490.00,1490.00),(532,531,24,1,1490.00,1490.00),(533,532,24,1,1490.00,1490.00),(534,533,25,1,490.00,490.00),(535,534,25,1,490.00,490.00),(536,535,25,1,490.00,490.00),(537,536,25,1,490.00,490.00),(538,537,25,1,490.00,490.00),(539,538,25,1,490.00,490.00),(540,539,25,1,490.00,490.00),(541,540,25,1,490.00,490.00),(542,541,26,1,1690.00,1690.00),(543,542,26,1,1690.00,1690.00),(544,543,26,1,1690.00,1690.00),(545,544,26,1,1690.00,1690.00),(546,545,26,1,1690.00,1690.00),(547,546,26,1,1690.00,1690.00),(548,547,26,1,1690.00,1690.00),(549,548,26,1,1690.00,1690.00),(550,549,27,1,590.00,590.00),(551,550,27,1,590.00,590.00),(552,551,27,1,590.00,590.00),(553,552,27,1,590.00,590.00),(554,553,27,1,590.00,590.00),(555,554,27,1,590.00,590.00),(556,555,27,1,590.00,590.00),(557,556,27,1,590.00,590.00),(558,557,27,1,590.00,590.00),(559,558,27,1,590.00,590.00),(560,559,27,1,590.00,590.00),(561,560,27,1,590.00,590.00),(562,561,27,1,590.00,590.00),(563,562,27,1,590.00,590.00),(564,563,27,1,590.00,590.00),(565,564,27,1,590.00,590.00),(566,565,27,1,590.00,590.00),(567,566,27,1,590.00,590.00),(568,567,27,1,590.00,590.00),(569,568,27,1,590.00,590.00),(570,569,27,1,590.00,590.00),(571,570,27,1,590.00,590.00),(572,571,27,1,590.00,590.00),(573,572,27,1,590.00,590.00),(574,573,28,1,650.00,650.00),(575,574,28,1,650.00,650.00),(576,575,28,1,650.00,650.00),(577,576,28,1,650.00,650.00),(578,577,28,1,650.00,650.00),(579,578,28,1,650.00,650.00),(580,579,28,1,650.00,650.00),(581,580,28,1,650.00,650.00),(582,581,28,1,650.00,650.00),(583,582,28,1,650.00,650.00),(584,583,28,1,650.00,650.00),(585,584,28,1,650.00,650.00),(586,585,28,1,650.00,650.00),(587,586,28,1,650.00,650.00),(588,587,28,1,650.00,650.00),(589,588,28,1,650.00,650.00),(590,589,29,1,750.00,750.00),(591,590,29,1,750.00,750.00),(592,591,29,1,750.00,750.00),(593,592,29,1,750.00,750.00),(594,593,29,1,750.00,750.00),(595,594,29,1,750.00,750.00),(596,595,29,1,750.00,750.00),(597,596,29,1,750.00,750.00),(598,597,30,1,480.00,480.00),(599,598,30,1,480.00,480.00),(600,599,30,1,480.00,480.00),(601,600,30,1,480.00,480.00),(602,601,30,1,480.00,480.00),(603,602,30,1,480.00,480.00),(604,603,30,1,480.00,480.00),(605,604,30,1,480.00,480.00),(606,605,30,1,480.00,480.00),(607,606,30,1,480.00,480.00),(608,607,30,1,480.00,480.00),(609,608,30,1,480.00,480.00),(610,609,30,1,480.00,480.00),(611,610,30,1,480.00,480.00),(612,611,30,1,480.00,480.00),(613,612,30,1,480.00,480.00);
/*!40000 ALTER TABLE `detalleventa` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `empleado`
--

DROP TABLE IF EXISTS `empleado`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `empleado` (
  `IdEmpleado` int NOT NULL AUTO_INCREMENT,
  `Nombre` varchar(100) NOT NULL,
  `Apellido` varchar(100) NOT NULL,
  `Documento` varchar(20) DEFAULT NULL,
  `Telefono` varchar(30) NOT NULL,
  `Mail` varchar(150) DEFAULT NULL,
  `Cargo` varchar(50) NOT NULL,
  PRIMARY KEY (`IdEmpleado`),
  UNIQUE KEY `Documento1` (`Documento`),
  KEY `FK_Empleado_Cargo` (`Cargo`),
  CONSTRAINT `FK_Empleado_Cargo` FOREIGN KEY (`Cargo`) REFERENCES `cargo` (`Nombre`) ON DELETE RESTRICT ON UPDATE RESTRICT
) ENGINE=InnoDB AUTO_INCREMENT=11 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `empleado`
--

LOCK TABLES `empleado` WRITE;
/*!40000 ALTER TABLE `empleado` DISABLE KEYS */;
INSERT INTO `empleado` VALUES (1,'Juan Pedro','Alvarez','3598613-2','095897845','juanpedroalvarez@hotmail.com','Veterinario'),(2,'Lucia','Montes','4857968-2','099856123','luciamontes1@gmail.com','Recepcionista'),(3,'Maria Luisa','Moreira','15968766-8','095849562','anamaria@hotmail.com','Personal de limpieza'),(4,'Ana Lucia','D','4968574-4','099635241','analu01@hotmail.com','Veterinario'),(5,'Pablo','Arocena','3658698-4','45862352','pabloaro1@gmail.com','Auxiliar veterinario'),(6,'Flavia ','Gutierrez','2658796-1','092563465','flaviagut@outlook.com','Vendedor'),(7,'Facundo','Suarez','3896366-9','091624232','facundo01@gmail.com','Veterinario'),(8,'Catalina','Ramirez','2595699-8','093659874','cataramirez@gmail.com','Peluquero canino'),(9,'Daniel','Suarez','1598795-6','091614114','danielsuarez@gmail.com','Peluquero canino'),(10,'Gustavo','Pintos','1589687-5','098785695','gustavopintos@gmail.com','Administrativo');
/*!40000 ALTER TABLE `empleado` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `favorito`
--

DROP TABLE IF EXISTS `favorito`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `favorito` (
  `IdFavorito` int NOT NULL AUTO_INCREMENT,
  `IdCliente` int NOT NULL,
  `IdProducto` int NOT NULL,
  PRIMARY KEY (`IdFavorito`),
  UNIQUE KEY `UQ_Favorito` (`IdCliente`,`IdProducto`),
  KEY `FK_Favorito_Producto` (`IdProducto`),
  CONSTRAINT `FK_Favorito_Cliente` FOREIGN KEY (`IdCliente`) REFERENCES `cliente` (`IdCliente`),
  CONSTRAINT `FK_Favorito_Producto` FOREIGN KEY (`IdProducto`) REFERENCES `producto` (`IdProducto`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `favorito`
--

LOCK TABLES `favorito` WRITE;
/*!40000 ALTER TABLE `favorito` DISABLE KEYS */;
INSERT INTO `favorito` VALUES (3,1,3);
/*!40000 ALTER TABLE `favorito` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `gasto`
--

DROP TABLE IF EXISTS `gasto`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `gasto` (
  `IdGasto` int NOT NULL AUTO_INCREMENT,
  `Fecha` date NOT NULL,
  `Concepto` varchar(200) NOT NULL,
  `Importe` decimal(10,2) NOT NULL,
  `TipoGasto` varchar(100) NOT NULL,
  PRIMARY KEY (`IdGasto`)
) ENGINE=InnoDB AUTO_INCREMENT=32 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `gasto`
--

LOCK TABLES `gasto` WRITE;
/*!40000 ALTER TABLE `gasto` DISABLE KEYS */;
INSERT INTO `gasto` VALUES (1,'2026-11-01','Pago de sueldos - octubre',185000.00,'Sueldos'),(2,'2026-11-05','Alquiler del local - noviembre',45000.00,'Alquiler'),(3,'2026-11-07','Factura de UTE (luz)',6800.00,'Servicios'),(4,'2026-11-07','Factura de OSE (agua)',2100.00,'Servicios'),(5,'2026-11-10','Internet y teléfono',3200.00,'Servicios'),(6,'2026-11-12','Compra de insumos de limpieza',4700.00,'Insumos'),(7,'2026-11-15','Compra de medicamentos',18500.00,'Compras'),(8,'2026-11-18','Alimento balanceado para stock',26000.00,'Compras'),(9,'2026-11-20','Mantenimiento de autoclave',9200.00,'Mantenimiento'),(10,'2026-11-25','Publicidad en redes sociales',5500.00,'Marketing'),(11,'2026-11-28','Pago de BPS',12500.00,'Impuestos'),(12,'2026-12-01','Pago de sueldos - noviembre',190000.00,'Sueldos'),(13,'2026-12-03','Alquiler del local - diciembre',45000.00,'Alquiler'),(14,'2026-12-05','Factura de UTE (luz)',7100.00,'Servicios'),(15,'2026-12-06','Compra de descartables',8300.00,'Insumos'),(16,'2026-12-08','Reparación de jaulas',6400.00,'Mantenimiento'),(17,'2026-12-09','Pago de DGI',15800.00,'Impuestos'),(18,'2026-12-10','Compra de vacunas',22000.00,'Compras');
/*!40000 ALTER TABLE `gasto` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `mascota`
--

DROP TABLE IF EXISTS `mascota`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `mascota` (
  `IdMascota` int NOT NULL AUTO_INCREMENT,
  `Nombre` varchar(100) NOT NULL,
  `Especie` varchar(50) NOT NULL,
  `Raza` varchar(100) DEFAULT NULL,
  `Sexo` varchar(20) DEFAULT NULL,
  `FechaNacimiento` date DEFAULT NULL,
  `Peso` decimal(6,2) DEFAULT NULL,
  `Observaciones` varchar(500) DEFAULT NULL,
  `IdCliente` int NOT NULL,
  `ImageKey` varchar(255) NOT NULL DEFAULT '',
  `ImageUrl` varchar(500) NOT NULL DEFAULT '',
  PRIMARY KEY (`IdMascota`),
  KEY `FK_Mascota_Cliente` (`IdCliente`),
  CONSTRAINT `FK_Mascota_Cliente` FOREIGN KEY (`IdCliente`) REFERENCES `cliente` (`IdCliente`)
) ENGINE=InnoDB AUTO_INCREMENT=17 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `mascota`
--

LOCK TABLES `mascota` WRITE;
/*!40000 ALTER TABLE `mascota` DISABLE KEYS */;
INSERT INTO `mascota` VALUES (1,'Lola','Perro','Caniche','Hembra','2026-08-06',8.50,NULL,1,'xPu0bVoF4LBNnu2Gh1ZJ9mRIKAlsdtUczBvPkpOQfYWGEoj8','https://85z6w0ep8j.ufs.sh/f/xPu0bVoF4LBNnu2Gh1ZJ9mRIKAlsdtUczBvPkpOQfYWGEoj8'),(2,'Rocco','Perro','Boxer','Macho','2021-02-14',24.50,'Muy activo. Control traumatológico por salto en el parque.',5,'','https://placedog.net/640/480?id=1'),(3,'Cleo','Gato','Siamés','Hembra','2022-05-28',4.30,'Gata de interior. Dermatitis leve por estrés; control semestral.',6,'','https://placecats.com/640/480?image=1'),(4,'Apolo','Perro','Border Collie','Macho','2020-11-09',18.20,'Alta energía; necesita ejercicio diario y estimulación mental.',7,'','https://placedog.net/640/480?id=2'),(5,'Freya','Gato','Persa','Hembra','2021-08-17',3.70,'Pelaje largo; cepillado diario y control de peso.',8,'','https://placecats.com/640/480?image=2'),(6,'Zeus','Perro','Golden Retriever','Macho','2019-12-03',30.10,'Soplo leve funcional; control cardiológico anual.',9,'','https://placedog.net/640/480?id=3'),(7,'Nina','Gato','Común Europeo','Hembra','2023-04-22',3.10,'Joven esterilizada; muy juguetona.',10,'','https://placecats.com/640/480?image=3'),(8,'Tango','Perro','Labrador','Macho','2021-06-11',27.80,'Tendencia a sobrepeso; dieta controlada.',11,'','https://placedog.net/640/480?id=4'),(9,'Mora','Gato','Angora','Hembra','2022-01-30',4.00,'Ojos llorosos; control oftalmológico.',12,'','https://placecats.com/640/480?image=4'),(10,'Kira','Perro','Husky Siberiano','Hembra','2020-03-19',21.40,'Muy sociable; requiere ejercicio intenso.',13,'','https://placedog.net/640/480?id=5'),(11,'Sasha','Gato','Bengalí','Hembra','2021-10-07',4.50,'Conducta territorial; se recomienda enriquecimiento ambiental.',14,'','https://placecats.com/640/480?image=5'),(12,'Balto','Perro','Doberman','Macho','2018-09-25',33.60,'Adulto mayor; control geriátrico y articular.',15,'','https://placedog.net/640/480?id=6'),(13,'Lía','Gato','Maine Coon','Hembra','2020-07-14',5.80,'Pelaje semilargo; cepillado 3 veces por semana.',16,'','https://placecats.com/640/480?image=6'),(14,'Oso','Perro','San Bernardo','Macho','2019-05-02',48.20,'Tamaño grande; displasia leve, evitar saltos.',17,'','https://placedog.net/640/480?id=7'),(15,'Zafiro','Gato','Ragdoll','Macho','2023-02-08',4.90,'Muy tranquilo; control de peso trimestral.',18,'','https://placecats.com/640/480?image=7'),(16,'Duque','Perro','Bulldog Francés','Macho','2022-12-01',12.30,'Braquicéfalo; evitar calor extremo y ejercicio intenso.',19,'','https://placedog.net/640/480?id=8');
/*!40000 ALTER TABLE `mascota` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `pago`
--

DROP TABLE IF EXISTS `pago`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `pago` (
  `IdPago` int NOT NULL AUTO_INCREMENT,
  `IdCliente` int NOT NULL,
  `IdVenta` int DEFAULT NULL,
  `Origen` varchar(20) NOT NULL DEFAULT 'CARRITO',
  `MercadoPagoOrderId` varchar(100) DEFAULT NULL,
  `Referencia` varchar(150) NOT NULL,
  `IdempotencyKey` varchar(100) NOT NULL,
  `Monto` decimal(10,2) NOT NULL,
  `Moneda` varchar(3) NOT NULL DEFAULT 'UYU',
  `Estado` varchar(30) NOT NULL DEFAULT 'PENDIENTE',
  `EstadoMercadoPago` varchar(50) DEFAULT NULL,
  `EstadoDetalle` varchar(250) DEFAULT NULL,
  `ItemsJson` longtext,
  `FechaCreacion` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `FechaActualizacion` datetime DEFAULT NULL,
  PRIMARY KEY (`IdPago`),
  UNIQUE KEY `UQ_Pago_MercadoPagoOrderId` (`MercadoPagoOrderId`),
  KEY `FK_Pago_Cliente` (`IdCliente`),
  KEY `FK_Pago_Venta` (`IdVenta`)
) ENGINE=InnoDB AUTO_INCREMENT=10 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `pago`
--

LOCK TABLES `pago` WRITE;
/*!40000 ALTER TABLE `pago` DISABLE KEYS */;
INSERT INTO `pago` VALUES (1,1,NULL,'CARRITO','ORDTST01M99NGDPX611MNTKQQNSFWR96','pago-f761308aa19247b69b8a562e3d77602f','86789dcb-ad9a-4c69-92a5-da6f2060d0ab',50.00,'UYU','PENDIENTE','created',NULL,'[{\"IdProducto\":3,\"Nombre\":\"Orejas de Vaca\",\"Cantidad\":1,\"PrecioUnitario\":50.00,\"Subtotal\":50.00}]','2026-12-07 22:50:20','2026-12-07 22:50:21'),(2,1,NULL,'CARRITO','ORDTST01M99NH3EMZ9PC6AEJPWY1VXGW','pago-ee61fcbdeb6a4fa7a37eb49a548fcaae','78bd970f-5384-4ab6-8910-63f8e4785c86',50.00,'UYU','PENDIENTE','created',NULL,'[{\"IdProducto\":3,\"Nombre\":\"Orejas de Vaca\",\"Cantidad\":1,\"PrecioUnitario\":50.00,\"Subtotal\":50.00}]','2026-12-07 22:50:43','2026-12-07 22:50:44'),(3,1,2,'CARRITO','ORDTST01M99NQT9G07YAA0D7AQTW98S9','pago-a7dcb199d67d496e8154606194162bc0','113d03c9-6a0f-4992-a86d-154714431a9f',50.00,'UYU','PAGADO','processed','accredited','[{\"IdProducto\":3,\"Nombre\":\"Orejas de Vaca\",\"Cantidad\":1,\"PrecioUnitario\":50.00,\"Subtotal\":50.00}]','2026-12-07 22:54:23','2026-12-07 23:13:07'),(4,1,NULL,'CARRITO','ORDTST01M99PVVNH038JMB3BEQX5X2KQ','pago-469d9792ae1844af854f250d7b0a2a2a','d900d69c-baaa-43e7-845e-11d20dc8cc83',50.00,'UYU','PENDIENTE','created',NULL,'[{\"IdProducto\":3,\"Nombre\":\"Orejas de Vaca\",\"Cantidad\":1,\"PrecioUnitario\":50.00,\"Subtotal\":50.00}]','2026-12-07 23:14:04','2026-12-07 23:14:05'),(5,1,NULL,'CARRITO','ORDTST01M99PW5RRCBFSG76368CVNEFD','pago-09931104302244f9b95cfe4be318fa67','bcd268dd-61e6-4d9a-a629-0d21b46b18f5',50.00,'UYU','PENDIENTE','created',NULL,'[{\"IdProducto\":3,\"Nombre\":\"Orejas de Vaca\",\"Cantidad\":1,\"PrecioUnitario\":50.00,\"Subtotal\":50.00}]','2026-12-07 23:14:14','2026-12-07 23:14:15'),(6,1,NULL,'CARRITO','ORDTST01M9BHJB04SATG0C7R8PW7TEH2','pago-7bdd0718af3d43519d2cceb5cd1167a3','4ccab55b-04d0-4156-9dc0-800743e29aa6',50.00,'UYU','PENDIENTE','created',NULL,'[{\"IdProducto\":3,\"Nombre\":\"Orejas de Vaca\",\"Cantidad\":1,\"PrecioUnitario\":50.00,\"Subtotal\":50.00}]','2026-12-08 16:19:56','2026-12-08 16:19:58'),(7,1,3,'CARRITO','ORDTST01M9BHX4WQZHBTXXNEEB467NE5','pago-fe26f752b8d4467ca9299d573401b6d3','ed810336-a987-4150-b937-eabb8e5022c6',50.00,'UYU','PAGADO','processed','accredited','[{\"IdProducto\":3,\"Nombre\":\"Orejas de Vaca\",\"Cantidad\":1,\"PrecioUnitario\":50.00,\"Subtotal\":50.00}]','2026-12-08 16:25:51','2026-12-08 16:27:05'),(8,1,NULL,'CARRITO','ORDTST01M9BKVEDCVS4MKYFTDZKNHT2V','pago-c011f2ab960b452aafb0643b6e7cb369','79d9364e-d207-443e-8e76-78fb7b0c9b99',50.00,'UYU','PENDIENTE','created',NULL,'[{\"IdProducto\":3,\"Nombre\":\"Orejas de Vaca\",\"Cantidad\":1,\"PrecioUnitario\":50.00,\"Subtotal\":50.00}]','2026-12-08 16:59:52','2026-12-08 16:59:53'),(9,1,4,'CARRITO','ORDTST01M9BKX6X0YB62M808GTTX9MNT','pago-85be7d2985264ebeaee92b4119ff4dea','24e9fe00-63c6-48fa-b969-038ac071eefd',50.00,'UYU','PAGADO','processed','accredited','[{\"IdProducto\":3,\"Nombre\":\"Orejas de Vaca\",\"Cantidad\":1,\"PrecioUnitario\":50.00,\"Subtotal\":50.00}]','2026-12-08 17:00:51','2026-12-08 17:01:48');
/*!40000 ALTER TABLE `pago` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `producto`
--

DROP TABLE IF EXISTS `producto`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `producto` (
  `IdProducto` int NOT NULL AUTO_INCREMENT,
  `Nombre` varchar(150) NOT NULL,
  `Descripcion` varchar(500) DEFAULT NULL,
  `CostoCompra` decimal(10,2) NOT NULL,
  `PrecioVenta` decimal(10,2) NOT NULL,
  `Stock` int NOT NULL,
  `IdCategoria` int NOT NULL,
  `ImageKey` varchar(255) DEFAULT NULL,
  `ImageUrl` varchar(500) DEFAULT NULL,
  `StockMinimo` int NOT NULL DEFAULT '5',
  `DiasEntregaProveedor` int NOT NULL DEFAULT '3',
  PRIMARY KEY (`IdProducto`),
  KEY `FK_Producto_Categoria` (`IdCategoria`),
  CONSTRAINT `FK_Producto_Categoria` FOREIGN KEY (`IdCategoria`) REFERENCES `categoriaproducto` (`IdCategoria`)
) ENGINE=InnoDB AUTO_INCREMENT=31 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `producto`
--

LOCK TABLES `producto` WRITE;
/*!40000 ALTER TABLE `producto` DISABLE KEYS */;
INSERT INTO `producto` VALUES (1,'Lager','Comida Premium',990.00,1599.00,110,1,'xPu0bVoF4LBNf36J5z9hOwRbEv8tqkZBKc5aAu1edY3JM492','https://85z6w0ep8j.ufs.sh/f/xPu0bVoF4LBNf36J5z9hOwRbEv8tqkZBKc5aAu1edY3JM492',10,4),(2,'Juguetes','Juego de Juguetes para Masticar de Goma Trenzados con Nudos ',50.00,250.00,1050,2,'xPu0bVoF4LBNw5cqEVLDRjCzK4nB2pZOSkyYJdEhs8aQoAGv','https://85z6w0ep8j.ufs.sh/f/xPu0bVoF4LBNw5cqEVLDRjCzK4nB2pZOSkyYJdEhs8aQoAGv',5,3),(3,'Orejas de Vaca','Un snack de orejas para perro es un masticable natural hecho principalmente de orejas deshidratadas —comúnmente de cerdo o vaca/res— sin aditivos ni conservantes artificiales.',15.00,50.00,1,3,'xPu0bVoF4LBNUl8SMlBurQKZaMHyF81L4XxoYC7qBsn9tVgN','https://85z6w0ep8j.ufs.sh/f/xPu0bVoF4LBNUl8SMlBurQKZaMHyF81L4XxoYC7qBsn9tVgN',5,3),(4,'Alimento Canino Adulto 15 kg','Alimento balanceado premium para perros adultos.',1450.00,2190.00,15,1,NULL,NULL,8,4),(5,'Alimento Canino Cachorro 10 kg','Formula para cachorros con proteinas de alta calidad.',1180.00,1790.00,22,1,NULL,NULL,6,4),(6,'Alimento Gato Adulto 10 kg','Alimento completo para gatos adultos.',1290.00,1950.00,6,1,NULL,NULL,5,5),(7,'Alimento Gato Esterilizado 7 kg','Control de peso para gatos esterilizados.',1120.00,1690.00,3,1,NULL,NULL,4,5),(8,'Alimento Humedo Lata 400 g','Alimento humedo sabor pollo y arroz.',95.00,160.00,48,1,NULL,NULL,12,3),(9,'Alimento Medicado Renal 2 kg','Dieta veterinaria para gatos con problemas renales.',980.00,1490.00,6,1,NULL,NULL,3,7),(10,'Pelota de Goma con Sonido','Pelota resistente con sonido para perros.',120.00,260.00,18,2,NULL,NULL,5,3),(11,'Cuerda Trenzada para Perro','Cuerda de algodon para juego y mordida.',85.00,190.00,7,2,NULL,NULL,4,3),(12,'Raton de Peluche para Gato','Juguete suave con cascabel para gatos.',60.00,150.00,25,2,NULL,NULL,6,3),(13,'Kong Clasico Mediano','Juguete rellenable de caucho natural.',420.00,790.00,4,2,NULL,NULL,3,5),(14,'Hueso de Cuero Natural','Masticable natural de cuero vacuno.',40.00,110.00,30,3,NULL,NULL,8,3),(15,'Snack Dental para Perro','Snack masticable para higiene dental.',70.00,160.00,3,3,NULL,NULL,6,3),(16,'Premio de Pollo Deshidratado','Premio natural de pechuga de pollo.',90.00,210.00,2,3,NULL,NULL,5,4),(17,'Shampoo Hipoalergenico 500 ml','Shampoo suave para pieles sensibles.',180.00,350.00,8,4,NULL,NULL,4,4),(18,'Jabon Antipulgas 250 ml','Jabon medicado contra pulgas y garrapatas.',210.00,390.00,11,4,NULL,NULL,4,4),(19,'Arena Sanitaria 10 kg','Arena aglomerante con control de olores.',320.00,540.00,20,4,NULL,NULL,8,3),(20,'Cepillo Deslanador','Cepillo para remover pelo muerto.',150.00,320.00,5,4,NULL,NULL,3,5),(21,'Toallitas Humedas 80 u','Toallitas de limpieza para mascotas.',95.00,190.00,16,4,NULL,NULL,6,3),(22,'Collar Ajustable','Collar de nylon con hebilla metalica.',130.00,290.00,4,5,NULL,NULL,3,5),(23,'Correa Retractil 5 m','Correa retractil con freno y mango ergonomico.',380.00,690.00,6,5,NULL,NULL,3,5),(24,'Cama Acolchada Mediana','Cama acolchada lavable para perros medianos.',850.00,1490.00,2,5,NULL,NULL,2,7),(25,'Comedero Doble Acero','Comedero doble de acero inoxidable.',260.00,490.00,9,5,NULL,NULL,3,4),(26,'Transportadora Mediana','Transportadora rigida con ventilacion.',980.00,1690.00,3,5,NULL,NULL,2,7),(27,'Antipulgas Pipeta 10-20 kg','Pipeta antipulgas para perros de 10 a 20 kg.',340.00,590.00,14,6,NULL,NULL,6,4),(28,'Pipeta Antipulgas 20-40 kg','Pipeta antipulgas para perros de 20 a 40 kg.',380.00,650.00,0,6,NULL,NULL,4,4),(29,'Vitaminas Articulares 60 u','Suplemento para articulaciones y movilidad.',420.00,750.00,5,6,NULL,NULL,4,6),(30,'Suplemento Calcio 250 ml','Calcio y fosforo para huesos fuertes.',260.00,480.00,1,6,NULL,NULL,3,6);
/*!40000 ALTER TABLE `producto` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `proveedor`
--

DROP TABLE IF EXISTS `proveedor`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `proveedor` (
  `IdProveedor` int NOT NULL AUTO_INCREMENT,
  `Nombre` varchar(150) NOT NULL,
  `Telefono` varchar(30) DEFAULT NULL,
  `Mail` varchar(150) DEFAULT NULL,
  `Direccion` varchar(200) DEFAULT NULL,
  PRIMARY KEY (`IdProveedor`)
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `proveedor`
--

LOCK TABLES `proveedor` WRITE;
/*!40000 ALTER TABLE `proveedor` DISABLE KEYS */;
INSERT INTO `proveedor` VALUES (1,'Distribuidora VetPet Uruguay','24101212','ventas@vetpet.example.com.ar','	Av. Italia 3500, Montevideo'),(2,'Nutricion Animal del Sur','24023344','ventas@nutricionalsur.example.com.br','Av. Italia 2450'),(3,'Importadora Mascotas Uruguay','29087766','pedidos@impmascotas.example.uy','Camino Carrasco 4100'),(4,'Farmacia Veterinaria Central','24115599','ventas@farmaciavet.example','Colonia 1234');
/*!40000 ALTER TABLE `proveedor` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `receta`
--

DROP TABLE IF EXISTS `receta`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `receta` (
  `IdReceta` int NOT NULL AUTO_INCREMENT,
  `Fecha` date NOT NULL,
  `Indicaciones` varchar(500) DEFAULT NULL,
  `IdConsulta` int NOT NULL,
  PRIMARY KEY (`IdReceta`),
  UNIQUE KEY `IdConsulta` (`IdConsulta`),
  CONSTRAINT `FK_Receta_Consulta` FOREIGN KEY (`IdConsulta`) REFERENCES `consulta` (`IdConsulta`)
) ENGINE=InnoDB AUTO_INCREMENT=18 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `receta`
--

LOCK TABLES `receta` WRITE;
/*!40000 ALTER TABLE `receta` DISABLE KEYS */;
INSERT INTO `receta` VALUES (1,'2026-12-02','Lola se encuentra con peso normal. \nSe indica vitaminas para su pelo, ya que la clienta consultó también por caída de pelos',1),(2,'2026-12-03','Dermatitis alérgica.\nMantener a Lola en un ambiente limpio y seco; evitar el contacto con césped alto, productos de limpieza fuertes o perfumes.\nSe inidca corticoide tópico Hidrocortisona para reducir rápidamente la inflamación y la picazón en dermatitis alérgicas o por contacto sin infección activa. Se agenda consulta en un mes.',2),(3,'2026-11-15','Reposo relativo por 7 días. Antiinflamatorio según indicación. Control en 10 días.',12),(4,'2026-11-18','Baño con shampoo hipoalergénico y jabón antipulgas cada 7 días durante 4 semanas. Antipulgas mensual.',9),(5,'2026-11-21','Mantener alimentación balanceada y paseos diarios. Control en 6 meses.',5),(6,'2026-11-24','Dieta para gatos esterilizados por 60 días. Agua fresca a disposición.',10),(7,'2026-11-26','Control cardiológico anual. Evitar calor extremo y ejercicio intenso.',14),(8,'2026-11-28','Esquema de vacunación anual. Control en 6 meses.',7),(9,'2026-12-01','Suplemento articular diario por 30 días. Fisioterapia suave 2 veces por semana.',11),(10,'2026-12-03','Limpieza ocular con toallitas 2 veces por día y gotas antiinflamatorias por 7 días.',13),(11,'2026-12-05','Mantener ejercicio diario y control anual.',4),(12,'2026-12-06','Enriquecimiento ambiental y feromonas. Control en 30 días.',16),(13,'2026-12-07','Suplemento articular diario. Control semestral con hemograma.',15),(14,'2026-12-08','Baño con shampoo hipoalergénico semanal y cepillado diario.',8),(15,'2026-12-09','Ayuno de 12 horas previo a cirugía. Control prequirúrgico.',17),(16,'2026-12-09','Mantener alimentación actual y control trimestral.',6),(17,'2026-12-10','Evitar calor extremo. Control en 6 meses.',3);
/*!40000 ALTER TABLE `receta` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `resena`
--

DROP TABLE IF EXISTS `resena`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `resena` (
  `IdResena` int NOT NULL AUTO_INCREMENT,
  `IdCliente` int NOT NULL,
  `IdServicioMascota` int DEFAULT NULL,
  `IdConsulta` int DEFAULT NULL,
  `Calificacion` int NOT NULL,
  `Comentario` varchar(1000) DEFAULT NULL,
  `Fecha` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`IdResena`),
  KEY `FK_Resena_Cliente` (`IdCliente`),
  KEY `FK_Resena_Consulta` (`IdConsulta`),
  KEY `FK_Resena_Servicio` (`IdServicioMascota`),
  CONSTRAINT `FK_Resena_Cliente` FOREIGN KEY (`IdCliente`) REFERENCES `cliente` (`IdCliente`),
  CONSTRAINT `FK_Resena_Consulta` FOREIGN KEY (`IdConsulta`) REFERENCES `consulta` (`IdConsulta`),
  CONSTRAINT `FK_Resena_Servicio` FOREIGN KEY (`IdServicioMascota`) REFERENCES `serviciomascota` (`IdServicioMascota`)
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `resena`
--

LOCK TABLES `resena` WRITE;
/*!40000 ALTER TABLE `resena` DISABLE KEYS */;
INSERT INTO `resena` VALUES (1,1,1,NULL,5,'Atención excelente!! 100% Recomendable!!!','2026-12-07 19:33:55'),(2,1,2,NULL,4,'Excelentes Veterinarios!!!','2026-12-07 19:34:48'),(3,1,NULL,2,4,NULL,'2026-12-07 19:35:05'),(4,1,NULL,1,5,'wooooooowwwwwwwwww','2026-12-07 19:35:21');
/*!40000 ALTER TABLE `resena` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `servicio`
--

DROP TABLE IF EXISTS `servicio`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `servicio` (
  `IdServicio` int NOT NULL AUTO_INCREMENT,
  `Nombre` varchar(100) NOT NULL,
  `Descripcion` varchar(300) DEFAULT NULL,
  `Precio` decimal(10,2) NOT NULL,
  PRIMARY KEY (`IdServicio`)
) ENGINE=InnoDB AUTO_INCREMENT=24 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `servicio`
--

LOCK TABLES `servicio` WRITE;
/*!40000 ALTER TABLE `servicio` DISABLE KEYS */;
INSERT INTO `servicio` VALUES (1,'Baño, secado ','	Higiene completa con productos adecuados para la mascota.',850.00),(2,'Peluquería canina','	Baño, corte de pelo, secado y cepillado.',1200.00),(3,'Limpieza de oídos','Higiene del conducto auditivo externo.',450.00),(4,'Limpieza dental','Eliminación de sarro y mantenimiento de la salud bucal.',2500.00),(5,'Castración canina','	Procedimiento quirúrgico de esterilización.',4500.00),(6,'Castración felina','	Procedimiento quirúrgico de esterilización felina.',3000.00),(7,'Desparasitación','	Administración de antiparasitarios según indicación veterinaria.',650.00),(8,'Colocación de microchip','	Implantación de microchip para identificación animal.',1550.00),(9,'Corte de uñas','Recorte higiénico de uñas.',350.00),(10,'Baño medicado','Baño con shampoo medicado según indicación veterinaria.',1100.00),(11,'Deslanado','Eliminación del pelo muerto con cepillado profundo.',950.00),(12,'Limpieza de glándulas anales','Vaciamiento higiénico de glándulas anales.',500.00),(13,'Corte de pelo para gatos','Corte sanitario e higiénico para gatos.',1400.00),(14,'Spa completo','Baño, secado, cepillado y perfume.',1800.00),(15,'Certificado de salud','Emisión de certificado de salud para viaje.',700.00),(16,'Aplicación de antipulgas','Aplicación de pipeta o comprimido antipulgas.',450.00);
/*!40000 ALTER TABLE `servicio` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `serviciomascota`
--

DROP TABLE IF EXISTS `serviciomascota`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `serviciomascota` (
  `IdServicioMascota` int NOT NULL AUTO_INCREMENT,
  `Fecha` date NOT NULL,
  `Precio` decimal(10,2) NOT NULL,
  `Observaciones` varchar(500) DEFAULT NULL,
  `IdMascota` int NOT NULL,
  `IdServicio` int NOT NULL,
  `IdEmpleado` int NOT NULL,
  PRIMARY KEY (`IdServicioMascota`),
  KEY `FK_ServicioMascota_Empleado` (`IdEmpleado`),
  KEY `FK_ServicioMascota_Mascota` (`IdMascota`),
  KEY `FK_ServicioMascota_Servicio` (`IdServicio`),
  CONSTRAINT `FK_ServicioMascota_Empleado` FOREIGN KEY (`IdEmpleado`) REFERENCES `empleado` (`IdEmpleado`),
  CONSTRAINT `FK_ServicioMascota_Mascota` FOREIGN KEY (`IdMascota`) REFERENCES `mascota` (`IdMascota`),
  CONSTRAINT `FK_ServicioMascota_Servicio` FOREIGN KEY (`IdServicio`) REFERENCES `servicio` (`IdServicio`)
) ENGINE=InnoDB AUTO_INCREMENT=18 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `serviciomascota`
--

LOCK TABLES `serviciomascota` WRITE;
/*!40000 ALTER TABLE `serviciomascota` DISABLE KEYS */;
INSERT INTO `serviciomascota` VALUES (1,'2026-12-03',1200.00,NULL,1,2,2),(2,'2026-12-03',450.00,'gdfgdff',1,3,1),(3,'2026-11-22',1200.00,'Corte de pelo y cepillado.',4,2,8),(4,'2026-11-19',450.00,'Limpieza suave; sin otitis.',3,3,9),(5,'2026-12-01',2500.00,'Limpieza dental completa.',8,4,1),(6,'2026-12-06',650.00,'Antiparasitario administrado.',11,7,1),(7,'2026-12-09',1550.00,'Microchip implantado sin incidencias.',14,8,1),(8,'2026-12-02',350.00,'Recorte higiénico.',5,9,9),(9,'2026-11-28',1100.00,'Baño completo con secado.',2,10,8),(10,'2026-12-05',1100.00,'Baño con shampoo hipoalergénico.',7,10,9),(11,'2026-12-08',1100.00,'Baño medicado por indicación veterinaria.',13,10,8),(12,'2026-12-04',950.00,'Cepillado profundo.',6,11,8),(13,'2026-12-07',500.00,'Vaciamiento higiénico.',12,12,9),(14,'2026-12-03',1400.00,'Corte sanitario.',9,13,9),(15,'2026-12-05',1800.00,'Baño, secado y perfume.',10,14,8),(16,'2026-12-09',1800.00,'Baño y secado.',15,14,9),(17,'2026-12-10',1800.00,'Baño completo.',16,14,8);
/*!40000 ALTER TABLE `serviciomascota` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `tipoconsulta`
--

DROP TABLE IF EXISTS `tipoconsulta`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `tipoconsulta` (
  `IdTipoConsulta` int NOT NULL AUTO_INCREMENT,
  `Nombre` varchar(100) NOT NULL,
  `Descripcion` varchar(300) DEFAULT NULL,
  `Precio` decimal(10,2) NOT NULL,
  PRIMARY KEY (`IdTipoConsulta`)
) ENGINE=InnoDB AUTO_INCREMENT=24 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `tipoconsulta`
--

LOCK TABLES `tipoconsulta` WRITE;
/*!40000 ALTER TABLE `tipoconsulta` DISABLE KEYS */;
INSERT INTO `tipoconsulta` VALUES (1,'Consulta general','Evaluación del estado general de salud de la mascota.',900.00),(2,'Consulta de urgencia','Atención veterinaria ante situaciones que requieren asistencia inmediata.',1800.00),(3,'Consulta de control','Seguimiento de la evolución clínica y tratamientos.',600.00),(4,'Consulta dermatológica','	Evaluación de problemas de piel, alergias y pelaje.',1200.00),(5,'Consulta nutricional','	Asesoramiento nutricional según las necesidades de la mascota.',1000.00),(6,'Consulta pediátrica','Control del crecimiento y desarrollo de cachorros.',900.00),(7,'Consulta traumatológica','	Evaluación de lesiones óseas, musculares y articulares.',1500.00),(8,'Consulta odontológica','	Evaluación de la salud bucal y dental.',1190.00),(9,'Consulta oftalmológica','Evaluación de ojos y visión.',1300.00),(10,'Consulta cardiológica','Evaluación cardiovascular y ecografía cardíaca básica.',2100.00),(11,'Consulta otorrinolaringológica','Evaluación de oídos, nariz y garganta.',1200.00),(12,'Consulta geriátrica','Control integral de mascotas mayores.',1100.00),(13,'Consulta etológica','Evaluación de conducta y comportamiento.',1400.00),(14,'Consulta infectológica','Diagnóstico y tratamiento de enfermedades infecciosas.',1600.00),(15,'Consulta prequirúrgica','Evaluación previa a cirugía y estudios preanestésicos.',1700.00),(16,'Consulta de rehabilitación','Seguimiento de fisioterapia y recuperación.',1250.00);
/*!40000 ALTER TABLE `tipoconsulta` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `turno`
--

DROP TABLE IF EXISTS `turno`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `turno` (
  `IdTurno` int NOT NULL AUTO_INCREMENT,
  `Fecha` date NOT NULL,
  `Hora` time NOT NULL,
  `Estado` varchar(30) NOT NULL,
  `TipoTurno` varchar(20) NOT NULL,
  `Motivo` varchar(300) DEFAULT NULL,
  `IdMascota` int NOT NULL,
  `IdServicio` int DEFAULT NULL,
  `IdVeterinario` int DEFAULT NULL,
  PRIMARY KEY (`IdTurno`),
  KEY `FK_Turno_Mascota` (`IdMascota`),
  KEY `FK_Turno_Servicio` (`IdServicio`),
  KEY `FK_Turno_Veterinario` (`IdVeterinario`),
  CONSTRAINT `FK_Turno_Mascota` FOREIGN KEY (`IdMascota`) REFERENCES `mascota` (`IdMascota`),
  CONSTRAINT `FK_turno_servicio_IdServicio` FOREIGN KEY (`IdServicio`) REFERENCES `servicio` (`IdServicio`),
  CONSTRAINT `FK_Turno_Veterinario` FOREIGN KEY (`IdVeterinario`) REFERENCES `veterinario` (`IdEmpleado`)
) ENGINE=InnoDB AUTO_INCREMENT=36 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `turno`
--

LOCK TABLES `turno` WRITE;
/*!40000 ALTER TABLE `turno` DISABLE KEYS */;
INSERT INTO `turno` VALUES (1,'2026-12-02','12:05:00','Realizado','Consulta',NULL,1,NULL,1),(2,'2026-12-05','09:00:00','Confirmado','Consulta','Quisiera consultar porque mi perra lola presenta  vómitos, diarrea, falta de apetito.',1,NULL,1),(3,'2027-01-20','09:00:00','Confirmado','Consulta','Control de la piel, peso, etc',1,NULL,1),(4,'2026-12-08','09:00:00','Confirmado','Consulta','Vacunar',1,NULL,4),(5,'2026-12-12','09:00:00','Pendiente','Consulta','Control anual y vacunación',2,NULL,1),(6,'2026-12-12','10:30:00','Pendiente','Consulta','Pérdida de pelo y picazón',3,NULL,4),(7,'2026-12-13','11:00:00','Pendiente','Consulta','Control de peso',4,NULL,1),(8,'2026-12-15','09:30:00','Confirmado','Consulta','Asesoramiento nutricional',5,NULL,4),(9,'2026-12-16','10:00:00','Confirmado','Consulta','Control cardiológico',6,NULL,7),(10,'2026-12-18','15:00:00','Confirmado','Consulta','Control general',7,NULL,1),(11,'2026-12-01','10:00:00','Realizado','Consulta','Cojera del tren posterior',8,NULL,4),(12,'2026-12-03','11:30:00','Realizado','Consulta','Control oftalmológico',9,NULL,7),(13,'2026-12-05','09:00:00','Realizado','Consulta','Control general',10,NULL,1),(14,'2026-12-20','09:00:00','Cancelado','Consulta','Cancelado por el tutor',11,NULL,7),(15,'2026-12-14','11:00:00','Pendiente','Servicio','Corte de uñas',12,9,NULL),(16,'2026-12-17','12:00:00','Pendiente','Servicio','Baño medicado',13,10,NULL),(17,'2026-12-19','09:00:00','Confirmado','Servicio','Deslanado',14,11,NULL),(18,'2026-12-22','10:30:00','Confirmado','Servicio','Corte de pelo para gatos',15,13,NULL),(19,'2026-11-26','10:00:00','Realizado','Servicio','Peluquería canina',16,2,NULL),(20,'2026-11-28','11:00:00','Realizado','Servicio','Baño medicado',2,10,NULL),(21,'2026-12-10','10:00:00','Cancelado','Servicio','Desparasitación',3,7,NULL),(22,'2026-12-21','14:00:00','Cancelado','Servicio','Colocación de microchip',4,8,NULL);
/*!40000 ALTER TABLE `turno` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `usuario`
--

DROP TABLE IF EXISTS `usuario`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `usuario` (
  `IdUsuario` int NOT NULL AUTO_INCREMENT,
  `NombreUsuario` varchar(100) NOT NULL,
  `PasswordHash` varchar(255) NOT NULL,
  `Rol` varchar(30) NOT NULL,
  `IdCliente` int DEFAULT NULL,
  `IdEmpleado` int DEFAULT NULL,
  `Activo` tinyint(1) NOT NULL DEFAULT '1',
  PRIMARY KEY (`IdUsuario`),
  UNIQUE KEY `NombreUsuario` (`NombreUsuario`),
  UNIQUE KEY `IdCliente1` (`IdCliente`),
  UNIQUE KEY `IdEmpleado` (`IdEmpleado`),
  CONSTRAINT `FK_Usuario_Cliente` FOREIGN KEY (`IdCliente`) REFERENCES `cliente` (`IdCliente`),
  CONSTRAINT `FK_Usuario_Empleado` FOREIGN KEY (`IdEmpleado`) REFERENCES `empleado` (`IdEmpleado`)
) ENGINE=InnoDB AUTO_INCREMENT=11 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `usuario`
--

LOCK TABLES `usuario` WRITE;
/*!40000 ALTER TABLE `usuario` DISABLE KEYS */;
INSERT INTO `usuario` VALUES (1,'AgustinaAdministradora','AQAAAAIAAYagAAAAECU2GsINFM+RDQ6yRuOVZtwsIBTDE3RuPCep372sSuF04vPorCbUFgmoErIWeg0CRg==','Administrador',NULL,NULL,1),(2,'AgustinaCliente','AQAAAAIAAYagAAAAELtBsaW3yw9y63kVm2xsutD3Wa7/nSL2LO8JKlTQX+c+lvP3nfUsmQnjW7CKgr6V8g==','Cliente',1,NULL,1),(3,'Natanael1','AQAAAAIAAYagAAAAEHCftemkubAHAKQCwgURvy18zdILe1YGenpBmcczySC/ctGMtgbKVQiF30df1YZbtg==','Cliente',3,NULL,1),(4,'Nata_Cabrera','AQAAAAIAAYagAAAAEJLlxhQdxqA9o9YUn6GTRd6Xi856TnCIxJZ8O8NSJWfseThwddZgaAxe86p90ekG5A==','Cliente',2,NULL,1),(5,'AnaMaria_01','AQAAAAIAAYagAAAAEACeH+l3R9lka3LpGF9Ryf0BHB3HhHGDI3x+aF0mkamQoBzzfEOhHIfBgAqUyje4xw==','Cliente',4,NULL,1),(8,'JuanPedroVet','AQAAAAIAAYagAAAAEGjUwVNzH2KfLokhmMw2E8CWIntacpGV/Sg1s0T9HSX4Pg0znZPGCqNa3Ok0Jw6BhA==','Veterinario',NULL,1,1),(9,'LuciaMontesRec','AQAAAAIAAYagAAAAEJbSQKzZSh0BIiMZend4wcpeweqs8qdBg9YQeaI5BBA9A+CdXUf1UgIZSP4hu1KaqA==','Recepcionista',NULL,2,1),(10,'AnaLuciaVet','AQAAAAIAAYagAAAAEJvhiizwI2Vu8EP8u8eIJ6j75yKMv6EkCTPLAy9PpF/JZylkrhxoNeHgDzbn/XvwGw==','Veterinario',NULL,4,1);
/*!40000 ALTER TABLE `usuario` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `vacuna`
--

DROP TABLE IF EXISTS `vacuna`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `vacuna` (
  `IdVacuna` int NOT NULL AUTO_INCREMENT,
  `Nombre` varchar(100) NOT NULL,
  `Descripcion` varchar(300) DEFAULT NULL,
  `DuracionMeses` int DEFAULT NULL,
  `Precio` decimal(10,2) NOT NULL,
  PRIMARY KEY (`IdVacuna`)
) ENGINE=InnoDB AUTO_INCREMENT=22 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `vacuna`
--

LOCK TABLES `vacuna` WRITE;
/*!40000 ALTER TABLE `vacuna` DISABLE KEYS */;
INSERT INTO `vacuna` VALUES (1,'Moquillo canino (distemper)','protege contra un virus grave que afecta los sistemas respiratorio, digestivo y nervioso.',3,350.00),(2,'Hepatitis infecciosa canina (adenovirus)','protege contra una infección viral que afecta principalmente al hígado.',12,596.00),(3,'Antirrábica','Previene la traqueobronquitis infecciosa canina (Bordetella bronchiseptica y Parainfluenza). Recomendada para perros que asisten a guarderías, peluquerías o parques.',11,950.00),(4,'Leishmaniosis Canina','Reduce el riesgo de desarrollar infección activa y enfermedad clínica tras la picadura del flebótomo transmisor de Leishmania infantum.\n',12,2800.00),(5,'Triple Felina (FVRCP)','Protege contra Rinotraqueítis viral felina, Calicivirus y Panleucopenia felina. Esquema inicial de cachorro seguido de refuerzo anual.',12,1300.00),(6,'Leucemia Felina (FeLV)','Previene la infección por el virus de la leucemia felina. Indicada para gatos con acceso al exterior o convivencia con otros felinos, previo test negativo.\n',12,1600.00),(7,'Parvovirus canino','Protege contra la parvovirosis canina, enfermedad grave del tracto digestivo.',12,620.00),(8,'Leptospirosis canina','Previene la leptospirosis, zoonosis transmitida por roedores y agua contaminada.',12,780.00),(9,'Traqueobronquitis infecciosa (Bordetella)','Protege contra la tos de las perreras.',12,690.00),(10,'Coronavirus canino','Previene la infección por coronavirus canino.',12,540.00),(11,'Giardia canina','Reduce la infección por Giardia duodenalis.',12,860.00),(12,'Clamidiosis felina','Protege contra Chlamydia felis, causa de conjuntivitis.',12,1120.00),(13,'Dermatofitosis (tiña)','Previene infecciones por hongos dermatofitos.',12,940.00),(14,'Influenza canina','Protege contra el virus de la influenza canina.',12,720.00);
/*!40000 ALTER TABLE `vacuna` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `vacunacion`
--

DROP TABLE IF EXISTS `vacunacion`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `vacunacion` (
  `IdVacunacion` int NOT NULL AUTO_INCREMENT,
  `Fecha` date NOT NULL,
  `ProximaFecha` date DEFAULT NULL,
  `Precio` decimal(10,2) NOT NULL,
  `Observaciones` varchar(500) DEFAULT NULL,
  `IdMascota` int NOT NULL,
  `IdVacuna` int NOT NULL,
  PRIMARY KEY (`IdVacunacion`),
  KEY `FK_Vacunacion_Mascota` (`IdMascota`),
  KEY `FK_Vacunacion_Vacuna` (`IdVacuna`),
  CONSTRAINT `FK_Vacunacion_Mascota` FOREIGN KEY (`IdMascota`) REFERENCES `mascota` (`IdMascota`),
  CONSTRAINT `FK_Vacunacion_Vacuna` FOREIGN KEY (`IdVacuna`) REFERENCES `vacuna` (`IdVacuna`)
) ENGINE=InnoDB AUTO_INCREMENT=33 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `vacunacion`
--

LOCK TABLES `vacunacion` WRITE;
/*!40000 ALTER TABLE `vacunacion` DISABLE KEYS */;
INSERT INTO `vacunacion` VALUES (1,'2026-12-18','2027-11-17',950.00,'Dosis de vacuna Antirrábica.\nDuración 12 meses cada dosis',1,3),(2,'2026-07-12','2026-12-16',350.00,'Dosis aplicada. Sin reacciones.',6,1),(3,'2026-08-01','2026-12-14',596.00,'Dosis aplicada. Sin incidencias.',4,2),(4,'2025-12-20','2026-12-20',950.00,'Refuerzo anual programado. Tutor confirmó asistencia.',2,3),(5,'2025-12-16','2026-12-16',950.00,'Refuerzo anual programado. Tutor confirmó.',6,3),(6,'2025-12-18','2026-12-18',950.00,'Refuerzo anual programado.',8,3),(7,'2025-12-20','2026-12-20',950.00,'Refuerzo anual programado.',10,3),(8,'2025-12-22','2026-12-22',950.00,'Refuerzo anual programado.',12,3),(9,'2025-12-24','2026-12-24',950.00,'Refuerzo anual programado. Se controlará peso.',14,3),(10,'2025-12-28','2026-12-28',950.00,'Refuerzo anual programado.',16,3),(11,'2026-09-10','2026-12-13',1300.00,'Dosis aplicada sin reacciones. Gata de interior.',3,5),(12,'2025-12-20','2026-12-20',1300.00,'Refuerzo anual programado.',5,5),(13,'2026-10-12','2026-12-19',1300.00,'Dosis aplicada. Sin reacciones.',9,5),(14,'2025-12-21','2026-12-21',1300.00,'Refuerzo anual programado.',11,5),(15,'2026-09-19','2026-12-23',1300.00,'Dosis aplicada sin incidencias.',13,5),(16,'2025-12-26','2026-12-26',1300.00,'Refuerzo anual programado.',15,5),(17,'2025-12-18','2026-12-18',1600.00,'Refuerzo programado. Test negativo previo.',3,6),(18,'2026-09-28','2026-12-17',1600.00,'Dosis aplicada sin incidencias.',7,6),(19,'2026-10-22','2026-12-21',1600.00,'Dosis aplicada. Sin reacciones.',11,6),(20,'2025-12-23','2026-12-23',1600.00,'Refuerzo anual programado.',13,6),(21,'2026-08-20','2026-12-12',620.00,'Dosis aplicada en miembro posterior derecho. Sin reacciones. Próxima dosis programada.',2,7),(22,'2025-12-22','2026-12-22',780.00,'Refuerzo anual programado.',4,8),(23,'2026-09-05','2026-12-28',780.00,'Dosis aplicada. Sin incidencias.',16,8),(24,'2026-08-30','2026-12-18',690.00,'Dosis aplicada. Sin reacciones.',8,9),(25,'2026-09-01','2026-12-20',540.00,'Dosis aplicada sin incidencias.',10,10),(26,'2026-08-14','2026-12-22',860.00,'Dosis aplicada. Sin reacciones adversas.',12,11),(27,'2026-10-05','2026-12-15',1120.00,'Dosis aplicada. Sin reacciones adversas.',5,12),(28,'2025-12-19','2026-12-19',1120.00,'Refuerzo anual programado.',9,12),(29,'2026-11-02','2026-12-26',1120.00,'Dosis aplicada sin reacciones.',15,12),(30,'2025-12-22','2026-12-22',940.00,'Refuerzo programado. Se revisará piel.',7,13),(31,'2026-07-25','2026-12-24',720.00,'Dosis aplicada. Sin reacciones.',14,14);
/*!40000 ALTER TABLE `vacunacion` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `venta`
--

DROP TABLE IF EXISTS `venta`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `venta` (
  `IdVenta` int NOT NULL AUTO_INCREMENT,
  `Fecha` datetime NOT NULL,
  `Total` decimal(10,2) NOT NULL,
  `IdCliente` int DEFAULT NULL,
  PRIMARY KEY (`IdVenta`),
  KEY `FK_Venta_Cliente` (`IdCliente`),
  CONSTRAINT `FK_Venta_Cliente` FOREIGN KEY (`IdCliente`) REFERENCES `cliente` (`IdCliente`)
) ENGINE=InnoDB AUTO_INCREMENT=613 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `venta`
--

LOCK TABLES `venta` WRITE;
/*!40000 ALTER TABLE `venta` DISABLE KEYS */;
INSERT INTO `venta` VALUES (1,'2026-12-02 21:48:34',28490.00,1),(2,'2026-12-07 22:58:39',50.00,1),(3,'2026-12-08 16:27:02',50.00,1),(4,'2026-12-08 17:01:44',50.00,1),(5,'2026-12-08 10:00:00',1599.00,1),(6,'2026-12-07 10:45:00',1599.00,2),(7,'2026-12-06 11:30:00',1599.00,3),(8,'2026-12-05 12:15:00',1599.00,4),(9,'2026-12-04 13:00:00',1599.00,1),(10,'2026-12-03 13:45:00',1599.00,2),(11,'2026-12-02 14:30:00',1599.00,3),(12,'2026-12-01 15:15:00',1599.00,4),(13,'2026-11-30 16:00:00',1599.00,1),(14,'2026-11-29 16:45:00',1599.00,2),(15,'2026-11-28 10:00:00',1599.00,3),(16,'2026-11-27 10:45:00',1599.00,4),(17,'2026-11-26 11:30:00',1599.00,1),(18,'2026-11-25 12:15:00',1599.00,2),(19,'2026-11-24 13:00:00',1599.00,3),(20,'2026-11-23 13:45:00',1599.00,4),(21,'2026-11-22 14:30:00',1599.00,1),(22,'2026-11-21 15:15:00',1599.00,2),(23,'2026-11-20 16:00:00',1599.00,3),(24,'2026-11-19 16:45:00',1599.00,4),(25,'2026-11-18 10:00:00',1599.00,1),(26,'2026-11-17 10:45:00',1599.00,2),(27,'2026-11-16 11:30:00',1599.00,3),(28,'2026-11-15 12:15:00',1599.00,4),(29,'2026-11-14 13:00:00',1599.00,1),(30,'2026-11-13 13:45:00',1599.00,2),(31,'2026-11-12 14:30:00',1599.00,3),(32,'2026-11-11 15:15:00',1599.00,4),(33,'2026-11-10 16:00:00',1599.00,1),(34,'2026-11-09 16:45:00',1599.00,2),(35,'2026-11-08 10:00:00',1599.00,3),(36,'2026-11-07 10:45:00',1599.00,4),(37,'2026-11-06 11:30:00',1599.00,1),(38,'2026-11-05 12:15:00',1599.00,2),(39,'2026-11-04 13:00:00',1599.00,3),(40,'2026-11-03 13:45:00',1599.00,4),(41,'2026-11-02 14:30:00',1599.00,1),(42,'2026-11-01 15:15:00',1599.00,2),(43,'2026-10-31 16:00:00',1599.00,3),(44,'2026-10-30 16:45:00',1599.00,4),(45,'2026-10-29 10:00:00',1599.00,1),(46,'2026-10-28 10:45:00',1599.00,2),(47,'2026-10-27 11:30:00',1599.00,3),(48,'2026-10-26 12:15:00',1599.00,4),(49,'2026-10-25 13:00:00',1599.00,1),(50,'2026-10-24 13:45:00',1599.00,2),(51,'2026-10-23 14:30:00',1599.00,3),(52,'2026-10-22 15:15:00',1599.00,4),(53,'2026-10-21 16:00:00',1599.00,1),(54,'2026-10-20 16:45:00',1599.00,2),(55,'2026-10-19 10:00:00',1599.00,3),(56,'2026-10-18 10:45:00',1599.00,4),(57,'2026-10-17 11:30:00',1599.00,1),(58,'2026-10-16 12:15:00',1599.00,2),(59,'2026-10-15 13:00:00',1599.00,3),(60,'2026-10-14 13:45:00',1599.00,4),(61,'2026-12-08 10:00:00',250.00,1),(62,'2026-12-01 10:45:00',250.00,2),(63,'2026-11-24 11:30:00',250.00,3),(64,'2026-11-17 12:15:00',250.00,4),(65,'2026-11-10 13:00:00',250.00,1),(66,'2026-11-03 13:45:00',250.00,2),(67,'2026-10-27 14:30:00',250.00,3),(68,'2026-10-20 15:15:00',250.00,4),(69,'2026-12-08 10:00:00',50.00,1),(70,'2026-12-07 10:45:00',50.00,2),(71,'2026-12-06 11:30:00',50.00,3),(72,'2026-12-05 12:15:00',50.00,4),(73,'2026-12-04 13:00:00',50.00,1),(74,'2026-12-03 13:45:00',50.00,2),(75,'2026-12-02 14:30:00',50.00,3),(76,'2026-12-01 15:15:00',50.00,4),(77,'2026-11-30 16:00:00',50.00,1),(78,'2026-11-29 16:45:00',50.00,2),(79,'2026-11-28 10:00:00',50.00,3),(80,'2026-11-27 10:45:00',50.00,4),(81,'2026-11-26 11:30:00',50.00,1),(82,'2026-11-25 12:15:00',50.00,2),(83,'2026-11-24 13:00:00',50.00,3),(84,'2026-11-23 13:45:00',50.00,4),(85,'2026-11-22 14:30:00',50.00,1),(86,'2026-11-21 15:15:00',50.00,2),(87,'2026-11-20 16:00:00',50.00,3),(88,'2026-11-19 16:45:00',50.00,4),(89,'2026-11-18 10:00:00',50.00,1),(90,'2026-11-17 10:45:00',50.00,2),(91,'2026-11-16 11:30:00',50.00,3),(92,'2026-11-15 12:15:00',50.00,4),(93,'2026-11-14 13:00:00',50.00,1),(94,'2026-11-13 13:45:00',50.00,2),(95,'2026-11-12 14:30:00',50.00,3),(96,'2026-11-11 15:15:00',50.00,4),(97,'2026-11-10 16:00:00',50.00,1),(98,'2026-11-09 16:45:00',50.00,2),(99,'2026-11-08 10:00:00',50.00,3),(100,'2026-11-07 10:45:00',50.00,4),(101,'2026-11-06 11:30:00',50.00,1),(102,'2026-11-05 12:15:00',50.00,2),(103,'2026-11-04 13:00:00',50.00,3),(104,'2026-11-03 13:45:00',50.00,4),(105,'2026-11-02 14:30:00',50.00,1),(106,'2026-11-01 15:15:00',50.00,2),(107,'2026-10-31 16:00:00',50.00,3),(108,'2026-10-30 16:45:00',50.00,4),(109,'2026-10-29 10:00:00',50.00,1),(110,'2026-10-28 10:45:00',50.00,2),(111,'2026-10-27 11:30:00',50.00,3),(112,'2026-10-26 12:15:00',50.00,4),(113,'2026-10-25 13:00:00',50.00,1),(114,'2026-10-24 13:45:00',50.00,2),(115,'2026-10-23 14:30:00',50.00,3),(116,'2026-10-22 15:15:00',50.00,4),(117,'2026-10-21 16:00:00',50.00,1),(118,'2026-10-20 16:45:00',50.00,2),(119,'2026-10-19 10:00:00',50.00,3),(120,'2026-10-18 10:45:00',50.00,4),(121,'2026-10-17 11:30:00',50.00,1),(122,'2026-10-16 12:15:00',50.00,2),(123,'2026-10-15 13:00:00',50.00,3),(124,'2026-10-14 13:45:00',50.00,4),(125,'2026-12-08 10:00:00',6570.00,1),(126,'2026-12-07 10:45:00',6570.00,2),(127,'2026-12-06 11:30:00',6570.00,3),(128,'2026-12-05 12:15:00',6570.00,4),(129,'2026-12-04 13:00:00',6570.00,1),(130,'2026-12-03 13:45:00',6570.00,2),(131,'2026-12-02 14:30:00',6570.00,3),(132,'2026-12-01 15:15:00',6570.00,4),(133,'2026-11-30 16:00:00',6570.00,1),(134,'2026-11-29 16:45:00',6570.00,2),(135,'2026-11-28 10:00:00',6570.00,3),(136,'2026-11-27 10:45:00',6570.00,4),(137,'2026-11-26 11:30:00',6570.00,1),(138,'2026-11-25 12:15:00',6570.00,2),(139,'2026-11-24 13:00:00',6570.00,3),(140,'2026-11-23 13:45:00',6570.00,4),(141,'2026-11-22 14:30:00',6570.00,1),(142,'2026-11-21 15:15:00',6570.00,2),(143,'2026-11-20 16:00:00',6570.00,3),(144,'2026-11-19 16:45:00',6570.00,4),(145,'2026-11-18 10:00:00',6570.00,1),(146,'2026-11-17 10:45:00',6570.00,2),(147,'2026-11-16 11:30:00',6570.00,3),(148,'2026-11-15 12:15:00',6570.00,4),(149,'2026-11-14 13:00:00',6570.00,1),(150,'2026-11-13 13:45:00',6570.00,2),(151,'2026-11-12 14:30:00',6570.00,3),(152,'2026-11-11 15:15:00',6570.00,4),(153,'2026-11-10 16:00:00',6570.00,1),(154,'2026-11-09 16:45:00',6570.00,2),(155,'2026-11-08 10:00:00',6570.00,3),(156,'2026-11-07 10:45:00',6570.00,4),(157,'2026-11-06 11:30:00',6570.00,1),(158,'2026-11-05 12:15:00',6570.00,2),(159,'2026-11-04 13:00:00',6570.00,3),(160,'2026-11-03 13:45:00',6570.00,4),(161,'2026-11-02 14:30:00',6570.00,1),(162,'2026-11-01 15:15:00',6570.00,2),(163,'2026-10-31 16:00:00',6570.00,3),(164,'2026-10-30 16:45:00',6570.00,4),(165,'2026-10-29 10:00:00',6570.00,1),(166,'2026-10-28 10:45:00',6570.00,2),(167,'2026-10-27 11:30:00',6570.00,3),(168,'2026-10-26 12:15:00',6570.00,4),(169,'2026-10-25 13:00:00',6570.00,1),(170,'2026-10-24 13:45:00',6570.00,2),(171,'2026-10-23 14:30:00',6570.00,3),(172,'2026-10-22 15:15:00',6570.00,4),(173,'2026-10-21 16:00:00',6570.00,1),(174,'2026-10-20 16:45:00',6570.00,2),(175,'2026-10-19 10:00:00',6570.00,3),(176,'2026-10-18 10:45:00',6570.00,4),(177,'2026-10-17 11:30:00',6570.00,1),(178,'2026-10-16 12:15:00',6570.00,2),(179,'2026-10-15 13:00:00',6570.00,3),(180,'2026-10-14 13:45:00',6570.00,4),(181,'2026-12-08 10:00:00',3580.00,1),(182,'2026-12-06 10:45:00',3580.00,2),(183,'2026-12-04 11:30:00',3580.00,3),(184,'2026-12-01 12:15:00',3580.00,4),(185,'2026-11-29 13:00:00',3580.00,1),(186,'2026-11-27 13:45:00',3580.00,2),(187,'2026-11-24 14:30:00',3580.00,3),(188,'2026-11-22 15:15:00',3580.00,4),(189,'2026-11-20 16:00:00',3580.00,1),(190,'2026-11-17 16:45:00',3580.00,2),(191,'2026-11-15 10:00:00',3580.00,3),(192,'2026-11-13 10:45:00',3580.00,4),(193,'2026-11-10 11:30:00',3580.00,1),(194,'2026-11-08 12:15:00',3580.00,2),(195,'2026-11-06 13:00:00',3580.00,3),(196,'2026-11-03 13:45:00',3580.00,4),(197,'2026-11-01 14:30:00',3580.00,1),(198,'2026-10-30 15:15:00',3580.00,2),(199,'2026-10-27 16:00:00',3580.00,3),(200,'2026-10-25 16:45:00',3580.00,4),(201,'2026-10-23 10:00:00',3580.00,1),(202,'2026-10-20 10:45:00',3580.00,2),(203,'2026-10-18 11:30:00',3580.00,3),(204,'2026-10-16 12:15:00',3580.00,4),(205,'2026-12-08 10:00:00',1950.00,1),(206,'2026-12-07 10:45:00',1950.00,2),(207,'2026-12-06 11:30:00',1950.00,3),(208,'2026-12-04 12:15:00',1950.00,4),(209,'2026-12-03 13:00:00',1950.00,1),(210,'2026-12-01 13:45:00',1950.00,2),(211,'2026-11-30 14:30:00',1950.00,3),(212,'2026-11-29 15:15:00',1950.00,4),(213,'2026-11-27 16:00:00',1950.00,1),(214,'2026-11-26 16:45:00',1950.00,2),(215,'2026-11-24 10:00:00',1950.00,3),(216,'2026-11-23 10:45:00',1950.00,4),(217,'2026-11-22 11:30:00',1950.00,1),(218,'2026-11-20 12:15:00',1950.00,2),(219,'2026-11-19 13:00:00',1950.00,3),(220,'2026-11-17 13:45:00',1950.00,4),(221,'2026-11-16 14:30:00',1950.00,1),(222,'2026-11-15 15:15:00',1950.00,2),(223,'2026-11-13 16:00:00',1950.00,3),(224,'2026-11-12 16:45:00',1950.00,4),(225,'2026-11-10 10:00:00',1950.00,1),(226,'2026-11-09 10:45:00',1950.00,2),(227,'2026-11-08 11:30:00',1950.00,3),(228,'2026-11-06 12:15:00',1950.00,4),(229,'2026-11-05 13:00:00',1950.00,1),(230,'2026-11-03 13:45:00',1950.00,2),(231,'2026-11-02 14:30:00',1950.00,3),(232,'2026-11-01 15:15:00',1950.00,4),(233,'2026-10-30 16:00:00',1950.00,1),(234,'2026-10-29 16:45:00',1950.00,2),(235,'2026-10-27 10:00:00',1950.00,3),(236,'2026-10-26 10:45:00',1950.00,4),(237,'2026-10-25 11:30:00',1950.00,1),(238,'2026-10-23 12:15:00',1950.00,2),(239,'2026-10-22 13:00:00',1950.00,3),(240,'2026-10-20 13:45:00',1950.00,4),(241,'2026-10-19 14:30:00',1950.00,1),(242,'2026-10-18 15:15:00',1950.00,2),(243,'2026-10-16 16:00:00',1950.00,3),(244,'2026-10-15 16:45:00',1950.00,4),(245,'2026-12-08 10:00:00',320.00,1),(246,'2026-12-07 10:45:00',320.00,2),(247,'2026-12-05 11:30:00',320.00,3),(248,'2026-12-03 12:15:00',320.00,4),(249,'2026-12-01 13:00:00',320.00,1),(250,'2026-11-30 13:45:00',320.00,2),(251,'2026-11-28 14:30:00',320.00,3),(252,'2026-11-26 15:15:00',320.00,4),(253,'2026-11-24 16:00:00',320.00,1),(254,'2026-11-23 16:45:00',320.00,2),(255,'2026-11-21 10:00:00',320.00,3),(256,'2026-11-19 10:45:00',320.00,4),(257,'2026-11-17 11:30:00',320.00,1),(258,'2026-11-16 12:15:00',320.00,2),(259,'2026-11-14 13:00:00',320.00,3),(260,'2026-11-12 13:45:00',320.00,4),(261,'2026-11-10 14:30:00',320.00,1),(262,'2026-11-09 15:15:00',320.00,2),(263,'2026-11-07 16:00:00',320.00,3),(264,'2026-11-05 16:45:00',320.00,4),(265,'2026-11-03 10:00:00',320.00,1),(266,'2026-11-02 10:45:00',320.00,2),(267,'2026-10-31 11:30:00',320.00,3),(268,'2026-10-29 12:15:00',320.00,4),(269,'2026-10-27 13:00:00',320.00,1),(270,'2026-10-26 13:45:00',320.00,2),(271,'2026-10-24 14:30:00',320.00,3),(272,'2026-10-22 15:15:00',320.00,4),(273,'2026-10-20 16:00:00',320.00,1),(274,'2026-10-19 16:45:00',320.00,2),(275,'2026-10-17 10:00:00',320.00,3),(276,'2026-10-15 10:45:00',320.00,4),(277,'2026-12-08 10:00:00',1490.00,1),(278,'2026-12-01 10:45:00',1490.00,2),(279,'2026-11-24 11:30:00',1490.00,3),(280,'2026-11-17 12:15:00',1490.00,4),(281,'2026-11-10 13:00:00',1490.00,1),(282,'2026-11-03 13:45:00',1490.00,2),(283,'2026-10-27 14:30:00',1490.00,3),(284,'2026-10-20 15:15:00',1490.00,4),(285,'2026-12-08 10:00:00',260.00,1),(286,'2026-12-06 10:45:00',260.00,2),(287,'2026-12-04 11:30:00',260.00,3),(288,'2026-12-01 12:15:00',260.00,4),(289,'2026-11-29 13:00:00',260.00,1),(290,'2026-11-27 13:45:00',260.00,2),(291,'2026-11-24 14:30:00',260.00,3),(292,'2026-11-22 15:15:00',260.00,4),(293,'2026-11-20 16:00:00',260.00,1),(294,'2026-11-17 16:45:00',260.00,2),(295,'2026-11-15 10:00:00',260.00,3),(296,'2026-11-13 10:45:00',260.00,4),(297,'2026-11-10 11:30:00',260.00,1),(298,'2026-11-08 12:15:00',260.00,2),(299,'2026-11-06 13:00:00',260.00,3),(300,'2026-11-03 13:45:00',260.00,4),(301,'2026-11-01 14:30:00',260.00,1),(302,'2026-10-30 15:15:00',260.00,2),(303,'2026-10-27 16:00:00',260.00,3),(304,'2026-10-25 16:45:00',260.00,4),(305,'2026-10-23 10:00:00',260.00,1),(306,'2026-10-20 10:45:00',260.00,2),(307,'2026-10-18 11:30:00',260.00,3),(308,'2026-10-16 12:15:00',260.00,4),(309,'2026-12-08 10:00:00',190.00,1),(310,'2026-12-05 10:45:00',190.00,2),(311,'2026-12-01 11:30:00',190.00,3),(312,'2026-11-28 12:15:00',190.00,4),(313,'2026-11-24 13:00:00',190.00,1),(314,'2026-11-21 13:45:00',190.00,2),(315,'2026-11-17 14:30:00',190.00,3),(316,'2026-11-14 15:15:00',190.00,4),(317,'2026-11-10 16:00:00',190.00,1),(318,'2026-11-07 16:45:00',190.00,2),(319,'2026-11-03 10:00:00',190.00,3),(320,'2026-10-31 10:45:00',190.00,4),(321,'2026-10-27 11:30:00',190.00,1),(322,'2026-10-24 12:15:00',190.00,2),(323,'2026-10-20 13:00:00',190.00,3),(324,'2026-10-17 13:45:00',190.00,4),(325,'2026-12-08 10:00:00',300.00,1),(326,'2026-12-05 10:45:00',300.00,2),(327,'2026-12-01 11:30:00',300.00,3),(328,'2026-11-28 12:15:00',300.00,4),(329,'2026-11-24 13:00:00',300.00,1),(330,'2026-11-21 13:45:00',300.00,2),(331,'2026-11-17 14:30:00',300.00,3),(332,'2026-11-14 15:15:00',300.00,4),(333,'2026-11-10 16:00:00',300.00,1),(334,'2026-11-07 16:45:00',300.00,2),(335,'2026-11-03 10:00:00',300.00,3),(336,'2026-10-31 10:45:00',300.00,4),(337,'2026-10-27 11:30:00',300.00,1),(338,'2026-10-24 12:15:00',300.00,2),(339,'2026-10-20 13:00:00',300.00,3),(340,'2026-10-17 13:45:00',300.00,4),(341,'2026-12-08 10:00:00',790.00,1),(342,'2026-12-01 10:45:00',790.00,2),(343,'2026-11-24 11:30:00',790.00,3),(344,'2026-11-17 12:15:00',790.00,4),(345,'2026-11-10 13:00:00',790.00,1),(346,'2026-11-03 13:45:00',790.00,2),(347,'2026-10-27 14:30:00',790.00,3),(348,'2026-10-20 15:15:00',790.00,4),(349,'2026-12-08 10:00:00',220.00,1),(350,'2026-12-06 10:45:00',220.00,2),(351,'2026-12-04 11:30:00',220.00,3),(352,'2026-12-01 12:15:00',220.00,4),(353,'2026-11-29 13:00:00',220.00,1),(354,'2026-11-27 13:45:00',220.00,2),(355,'2026-11-24 14:30:00',220.00,3),(356,'2026-11-22 15:15:00',220.00,4),(357,'2026-11-20 16:00:00',220.00,1),(358,'2026-11-17 16:45:00',220.00,2),(359,'2026-11-15 10:00:00',220.00,3),(360,'2026-11-13 10:45:00',220.00,4),(361,'2026-11-10 11:30:00',220.00,1),(362,'2026-11-08 12:15:00',220.00,2),(363,'2026-11-06 13:00:00',220.00,3),(364,'2026-11-03 13:45:00',220.00,4),(365,'2026-11-01 14:30:00',220.00,1),(366,'2026-10-30 15:15:00',220.00,2),(367,'2026-10-27 16:00:00',220.00,3),(368,'2026-10-25 16:45:00',220.00,4),(369,'2026-10-23 10:00:00',220.00,1),(370,'2026-10-20 10:45:00',220.00,2),(371,'2026-10-18 11:30:00',220.00,3),(372,'2026-10-16 12:15:00',220.00,4),(373,'2026-12-08 10:00:00',160.00,1),(374,'2026-12-07 10:45:00',160.00,2),(375,'2026-12-05 11:30:00',160.00,3),(376,'2026-12-03 12:15:00',160.00,4),(377,'2026-12-01 13:00:00',160.00,1),(378,'2026-11-30 13:45:00',160.00,2),(379,'2026-11-28 14:30:00',160.00,3),(380,'2026-11-26 15:15:00',160.00,4),(381,'2026-11-24 16:00:00',160.00,1),(382,'2026-11-23 16:45:00',160.00,2),(383,'2026-11-21 10:00:00',160.00,3),(384,'2026-11-19 10:45:00',160.00,4),(385,'2026-11-17 11:30:00',160.00,1),(386,'2026-11-16 12:15:00',160.00,2),(387,'2026-11-14 13:00:00',160.00,3),(388,'2026-11-12 13:45:00',160.00,4),(389,'2026-11-10 14:30:00',160.00,1),(390,'2026-11-09 15:15:00',160.00,2),(391,'2026-11-07 16:00:00',160.00,3),(392,'2026-11-05 16:45:00',160.00,4),(393,'2026-11-03 10:00:00',160.00,1),(394,'2026-11-02 10:45:00',160.00,2),(395,'2026-10-31 11:30:00',160.00,3),(396,'2026-10-29 12:15:00',160.00,4),(397,'2026-10-27 13:00:00',160.00,1),(398,'2026-10-26 13:45:00',160.00,2),(399,'2026-10-24 14:30:00',160.00,3),(400,'2026-10-22 15:15:00',160.00,4),(401,'2026-10-20 16:00:00',160.00,1),(402,'2026-10-19 16:45:00',160.00,2),(403,'2026-10-17 10:00:00',160.00,3),(404,'2026-10-15 10:45:00',160.00,4),(405,'2026-12-08 10:00:00',210.00,1),(406,'2026-12-06 10:45:00',210.00,2),(407,'2026-12-04 11:30:00',210.00,3),(408,'2026-12-01 12:15:00',210.00,4),(409,'2026-11-29 13:00:00',210.00,1),(410,'2026-11-27 13:45:00',210.00,2),(411,'2026-11-24 14:30:00',210.00,3),(412,'2026-11-22 15:15:00',210.00,4),(413,'2026-11-20 16:00:00',210.00,1),(414,'2026-11-17 16:45:00',210.00,2),(415,'2026-11-15 10:00:00',210.00,3),(416,'2026-11-13 10:45:00',210.00,4),(417,'2026-11-10 11:30:00',210.00,1),(418,'2026-11-08 12:15:00',210.00,2),(419,'2026-11-06 13:00:00',210.00,3),(420,'2026-11-03 13:45:00',210.00,4),(421,'2026-11-01 14:30:00',210.00,1),(422,'2026-10-30 15:15:00',210.00,2),(423,'2026-10-27 16:00:00',210.00,3),(424,'2026-10-25 16:45:00',210.00,4),(425,'2026-10-23 10:00:00',210.00,1),(426,'2026-10-20 10:45:00',210.00,2),(427,'2026-10-18 11:30:00',210.00,3),(428,'2026-10-16 12:15:00',210.00,4),(429,'2026-12-08 10:00:00',350.00,1),(430,'2026-12-05 10:45:00',350.00,2),(431,'2026-12-01 11:30:00',350.00,3),(432,'2026-11-28 12:15:00',350.00,4),(433,'2026-11-24 13:00:00',350.00,1),(434,'2026-11-21 13:45:00',350.00,2),(435,'2026-11-17 14:30:00',350.00,3),(436,'2026-11-14 15:15:00',350.00,4),(437,'2026-11-10 16:00:00',350.00,1),(438,'2026-11-07 16:45:00',350.00,2),(439,'2026-11-03 10:00:00',350.00,3),(440,'2026-10-31 10:45:00',350.00,4),(441,'2026-10-27 11:30:00',350.00,1),(442,'2026-10-24 12:15:00',350.00,2),(443,'2026-10-20 13:00:00',350.00,3),(444,'2026-10-17 13:45:00',350.00,4),(445,'2026-12-08 10:00:00',390.00,1),(446,'2026-12-01 10:45:00',390.00,2),(447,'2026-11-24 11:30:00',390.00,3),(448,'2026-11-17 12:15:00',390.00,4),(449,'2026-11-10 13:00:00',390.00,1),(450,'2026-11-03 13:45:00',390.00,2),(451,'2026-10-27 14:30:00',390.00,3),(452,'2026-10-20 15:15:00',390.00,4),(453,'2026-12-08 10:00:00',540.00,1),(454,'2026-12-07 10:45:00',540.00,2),(455,'2026-12-05 11:30:00',540.00,3),(456,'2026-12-03 12:15:00',540.00,4),(457,'2026-12-01 13:00:00',540.00,1),(458,'2026-11-30 13:45:00',540.00,2),(459,'2026-11-28 14:30:00',540.00,3),(460,'2026-11-26 15:15:00',540.00,4),(461,'2026-11-24 16:00:00',540.00,1),(462,'2026-11-23 16:45:00',540.00,2),(463,'2026-11-21 10:00:00',540.00,3),(464,'2026-11-19 10:45:00',540.00,4),(465,'2026-11-17 11:30:00',540.00,1),(466,'2026-11-16 12:15:00',540.00,2),(467,'2026-11-14 13:00:00',540.00,3),(468,'2026-11-12 13:45:00',540.00,4),(469,'2026-11-10 14:30:00',540.00,1),(470,'2026-11-09 15:15:00',540.00,2),(471,'2026-11-07 16:00:00',540.00,3),(472,'2026-11-05 16:45:00',540.00,4),(473,'2026-11-03 10:00:00',540.00,1),(474,'2026-11-02 10:45:00',540.00,2),(475,'2026-10-31 11:30:00',540.00,3),(476,'2026-10-29 12:15:00',540.00,4),(477,'2026-10-27 13:00:00',540.00,1),(478,'2026-10-26 13:45:00',540.00,2),(479,'2026-10-24 14:30:00',540.00,3),(480,'2026-10-22 15:15:00',540.00,4),(481,'2026-10-20 16:00:00',540.00,1),(482,'2026-10-19 16:45:00',540.00,2),(483,'2026-10-17 10:00:00',540.00,3),(484,'2026-10-15 10:45:00',540.00,4),(485,'2026-12-08 10:00:00',320.00,1),(486,'2026-12-01 10:45:00',320.00,2),(487,'2026-11-24 11:30:00',320.00,3),(488,'2026-11-17 12:15:00',320.00,4),(489,'2026-11-10 13:00:00',320.00,1),(490,'2026-11-03 13:45:00',320.00,2),(491,'2026-10-27 14:30:00',320.00,3),(492,'2026-10-20 15:15:00',320.00,4),(493,'2026-12-08 10:00:00',190.00,1),(494,'2026-12-05 10:45:00',190.00,2),(495,'2026-12-01 11:30:00',190.00,3),(496,'2026-11-28 12:15:00',190.00,4),(497,'2026-11-24 13:00:00',190.00,1),(498,'2026-11-21 13:45:00',190.00,2),(499,'2026-11-17 14:30:00',190.00,3),(500,'2026-11-14 15:15:00',190.00,4),(501,'2026-11-10 16:00:00',190.00,1),(502,'2026-11-07 16:45:00',190.00,2),(503,'2026-11-03 10:00:00',190.00,3),(504,'2026-10-31 10:45:00',190.00,4),(505,'2026-10-27 11:30:00',190.00,1),(506,'2026-10-24 12:15:00',190.00,2),(507,'2026-10-20 13:00:00',190.00,3),(508,'2026-10-17 13:45:00',190.00,4),(509,'2026-12-08 10:00:00',290.00,1),(510,'2026-12-01 10:45:00',290.00,2),(511,'2026-11-24 11:30:00',290.00,3),(512,'2026-11-17 12:15:00',290.00,4),(513,'2026-11-10 13:00:00',290.00,1),(514,'2026-11-03 13:45:00',290.00,2),(515,'2026-10-27 14:30:00',290.00,3),(516,'2026-10-20 15:15:00',290.00,4),(517,'2026-12-08 10:00:00',690.00,1),(518,'2026-12-01 10:45:00',690.00,2),(519,'2026-11-24 11:30:00',690.00,3),(520,'2026-11-17 12:15:00',690.00,4),(521,'2026-11-10 13:00:00',690.00,1),(522,'2026-11-03 13:45:00',690.00,2),(523,'2026-10-27 14:30:00',690.00,3),(524,'2026-10-20 15:15:00',690.00,4),(525,'2026-12-08 10:00:00',1490.00,1),(526,'2026-12-01 10:45:00',1490.00,2),(527,'2026-11-24 11:30:00',1490.00,3),(528,'2026-11-17 12:15:00',1490.00,4),(529,'2026-11-10 13:00:00',1490.00,1),(530,'2026-11-03 13:45:00',1490.00,2),(531,'2026-10-27 14:30:00',1490.00,3),(532,'2026-10-20 15:15:00',1490.00,4),(533,'2026-12-08 10:00:00',490.00,1),(534,'2026-12-01 10:45:00',490.00,2),(535,'2026-11-24 11:30:00',490.00,3),(536,'2026-11-17 12:15:00',490.00,4),(537,'2026-11-10 13:00:00',490.00,1),(538,'2026-11-03 13:45:00',490.00,2),(539,'2026-10-27 14:30:00',490.00,3),(540,'2026-10-20 15:15:00',490.00,4),(541,'2026-12-08 10:00:00',1690.00,1),(542,'2026-12-01 10:45:00',1690.00,2),(543,'2026-11-24 11:30:00',1690.00,3),(544,'2026-11-17 12:15:00',1690.00,4),(545,'2026-11-10 13:00:00',1690.00,1),(546,'2026-11-03 13:45:00',1690.00,2),(547,'2026-10-27 14:30:00',1690.00,3),(548,'2026-10-20 15:15:00',1690.00,4),(549,'2026-12-08 10:00:00',590.00,1),(550,'2026-12-06 10:45:00',590.00,2),(551,'2026-12-04 11:30:00',590.00,3),(552,'2026-12-01 12:15:00',590.00,4),(553,'2026-11-29 13:00:00',590.00,1),(554,'2026-11-27 13:45:00',590.00,2),(555,'2026-11-24 14:30:00',590.00,3),(556,'2026-11-22 15:15:00',590.00,4),(557,'2026-11-20 16:00:00',590.00,1),(558,'2026-11-17 16:45:00',590.00,2),(559,'2026-11-15 10:00:00',590.00,3),(560,'2026-11-13 10:45:00',590.00,4),(561,'2026-11-10 11:30:00',590.00,1),(562,'2026-11-08 12:15:00',590.00,2),(563,'2026-11-06 13:00:00',590.00,3),(564,'2026-11-03 13:45:00',590.00,4),(565,'2026-11-01 14:30:00',590.00,1),(566,'2026-10-30 15:15:00',590.00,2),(567,'2026-10-27 16:00:00',590.00,3),(568,'2026-10-25 16:45:00',590.00,4),(569,'2026-10-23 10:00:00',590.00,1),(570,'2026-10-20 10:45:00',590.00,2),(571,'2026-10-18 11:30:00',590.00,3),(572,'2026-10-16 12:15:00',590.00,4),(573,'2026-12-08 10:00:00',650.00,1),(574,'2026-12-05 10:45:00',650.00,2),(575,'2026-12-01 11:30:00',650.00,3),(576,'2026-11-28 12:15:00',650.00,4),(577,'2026-11-24 13:00:00',650.00,1),(578,'2026-11-21 13:45:00',650.00,2),(579,'2026-11-17 14:30:00',650.00,3),(580,'2026-11-14 15:15:00',650.00,4),(581,'2026-11-10 16:00:00',650.00,1),(582,'2026-11-07 16:45:00',650.00,2),(583,'2026-11-03 10:00:00',650.00,3),(584,'2026-10-31 10:45:00',650.00,4),(585,'2026-10-27 11:30:00',650.00,1),(586,'2026-10-24 12:15:00',650.00,2),(587,'2026-10-20 13:00:00',650.00,3),(588,'2026-10-17 13:45:00',650.00,4),(589,'2026-12-08 10:00:00',750.00,1),(590,'2026-12-01 10:45:00',750.00,2),(591,'2026-11-24 11:30:00',750.00,3),(592,'2026-11-17 12:15:00',750.00,4),(593,'2026-11-10 13:00:00',750.00,1),(594,'2026-11-03 13:45:00',750.00,2),(595,'2026-10-27 14:30:00',750.00,3),(596,'2026-10-20 15:15:00',750.00,4),(597,'2026-12-08 10:00:00',480.00,1),(598,'2026-12-05 10:45:00',480.00,2),(599,'2026-12-01 11:30:00',480.00,3),(600,'2026-11-28 12:15:00',480.00,4),(601,'2026-11-24 13:00:00',480.00,1),(602,'2026-11-21 13:45:00',480.00,2),(603,'2026-11-17 14:30:00',480.00,3),(604,'2026-11-14 15:15:00',480.00,4),(605,'2026-11-10 16:00:00',480.00,1),(606,'2026-11-07 16:45:00',480.00,2),(607,'2026-11-03 10:00:00',480.00,3),(608,'2026-10-31 10:45:00',480.00,4),(609,'2026-10-27 11:30:00',480.00,1),(610,'2026-10-24 12:15:00',480.00,2),(611,'2026-10-20 13:00:00',480.00,3),(612,'2026-10-17 13:45:00',480.00,4);
/*!40000 ALTER TABLE `venta` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `veterinario`
--

DROP TABLE IF EXISTS `veterinario`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `veterinario` (
  `IdEmpleado` int NOT NULL,
  `Especialidad` varchar(100) DEFAULT NULL,
  `Matricula` varchar(50) DEFAULT NULL,
  PRIMARY KEY (`IdEmpleado`),
  UNIQUE KEY `Matricula` (`Matricula`),
  CONSTRAINT `FK_Veterinario_Empleado` FOREIGN KEY (`IdEmpleado`) REFERENCES `empleado` (`IdEmpleado`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `veterinario`
--

LOCK TABLES `veterinario` WRITE;
/*!40000 ALTER TABLE `veterinario` DISABLE KEYS */;
INSERT INTO `veterinario` VALUES (1,'Cirugía Veterinaria','157117'),(4,'Cirugía Veterinaria','152458'),(7,'Dermatologo','162356');
/*!40000 ALTER TABLE `veterinario` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Dumping routines for database 'veterinaria2'
--
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-12-11  2:48:24
