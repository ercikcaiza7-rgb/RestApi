-- 1. Agregar la columna Imagen a la tabla Platos (si aún no la tiene en local)
IF COL_LENGTH('dbo.Platos', 'Imagen') IS NULL
BEGIN
    ALTER TABLE dbo.Platos ADD Imagen NVARCHAR(500) NULL;
END

-- 2. Sincronizar la contraseña de Ana Mesera y Carlos Cocina con la de Erick
UPDATE dbo.Usuarios
SET PasswordHash = (SELECT PasswordHash FROM dbo.Usuarios WHERE Correo = 'erick.caiza@itq.edu.ec')
WHERE Correo IN ('ana@itq.ec', 'cocina@itq.edu.ec');


-- 1. ACTUALIZAR NOMBRES, CATEGORÍA E IMÁGENES DE TUS PLATOS EXISTENTES
UPDATE dbo.Platos SET Imagen = '/platos/encebollado.jpg', Descripcion = 'Sopa tradicional de albacora con yuca, cebolla curtida y chifles.' WHERE Id = 1;
UPDATE dbo.Platos SET Imagen = '/platos/seco-pollo.jpg', Descripcion = 'Presa de pollo jugosa en salsa de naranjilla y cerveza, con arroz amarillo y maduro.' WHERE Id = 2;
UPDATE dbo.Platos SET Imagen = '/platos/limonada.jpg', Descripcion = 'Limonada fresca recién exprimida con hielo.' WHERE Id = 3;
UPDATE dbo.Platos SET Nombre = 'Cocada', CategoriaId = 4, Imagen = '/platos/cocada.jpg', Descripcion = 'Dulce tradicional ecuatoriano de coco rallado y panela.' WHERE Id = 7;
UPDATE dbo.Platos SET Imagen = '/platos/guatita.jpg', Descripcion = 'Mondongo cocinado en salsa cremosa de maní con papas y arroz blanco.' WHERE Id = 8;
UPDATE dbo.Platos SET Imagen = '/platos/maremoto.jpg', Descripcion = 'Bebida refrescante de la casa.' WHERE Id = 9;
UPDATE dbo.Platos SET Nombre = 'Hornado', Imagen = '/platos/hornado.jpg', Descripcion = 'Cerdo horneado lentamente acompañado de llapingachos, mote y agrio.' WHERE Id = 10;
UPDATE dbo.Platos SET Imagen = '/platos/fritada.jpg', Descripcion = 'Carne de cerdo dorada con mote, maduro frito, tostado y curtido.' WHERE Id = 11;
UPDATE dbo.Platos SET Imagen = '/platos/spaguetti.jpg', Descripcion = 'Pasta al dente bañada en salsa boloñesa artesanal y queso parmesano.' WHERE Id = 12;

-- 2. AGREGAR 3 PLATOS NUEVOS PARA COMPLETAR LAS CATEGORÍAS (SIN DUPLICAR)
INSERT INTO dbo.Platos (Nombre, Descripcion, Precio, CategoriaId, Disponible, Imagen)
SELECT v.Nombre, v.Descripcion, v.Precio, v.CategoriaId, 1, v.Imagen
FROM (VALUES
    ('Locro de papa', 'Sopa cremosa de papa chola con queso fresco, aguacate y tostado.', 5.00, 1, '/platos/locro-papa.jpg'),
    ('Jugo de mora natural', 'Jugo natural de mora andina recién licuado.', 2.00, 3, '/platos/jugo-mora.jpg'),
    ('Higos con queso', 'Higos calados en miel de panela acompañados de queso tierno.', 3.25, 4, '/platos/higos-queso.jpg')
) AS v(Nombre, Descripcion, Precio, CategoriaId, Imagen)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Platos p WHERE p.Nombre = v.Nombre);

-- 3. AGREGAR MESAS 3, 4, 5 Y 6 (SIN DUPLICAR)
INSERT INTO dbo.Mesas (Numero, Capacidad)
SELECT v.Numero, v.Capacidad
FROM (VALUES
    (3, 4),
    (4, 6),
    (5, 2),
    (6, 4)
) AS v(Numero, Capacidad)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Mesas m WHERE m.Numero = v.Numero);


---nuevos platos y categorias 
-- 1. AGREGAR 2 CATEGORÍAS NUEVAS (SIN DUPLICAR LAS EXISTENTES)

INSERT INTO dbo.Categorias (Nombre)
SELECT v.Nombre
FROM (VALUES
    ('Entradas y Picadas'),
    ('Desayunos')
) AS v(Nombre)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Categorias c WHERE c.Nombre = v.Nombre);

-- 2. AGREGAR 8 PLATOS NUEVOS ENLAZADOS A SUS CATEGORÍAS (SIN DUPLICAR)
INSERT INTO dbo.Platos (Nombre, Descripcion, Precio, CategoriaId, Disponible, Imagen)
SELECT v.Nombre, v.Descripcion, v.Precio, c.Id, 1, v.Imagen
FROM (VALUES
    ('Caldo de gallina', 'Sopa criolla de gallina de campo con papas, zanahoria y cilantro fresco.', 5.50, 'Sopas', '/platos/caldo-gallina.jpg'),
    ('Yahuarlocro', 'Locro tradicional de papa con menudencias, aguacate, tomate y cebolla.', 6.00, 'Sopas', '/platos/yahuarlocro.jpg'),
    ('Churrasco ecuatoriano', 'Filete de res a la plancha con huevo frito, arroz, papas fritas, aguacate y curtido.', 7.50, 'Platos fuertes', '/platos/churrasco.jpg'),
    ('Ceviche de camarón', 'Camarones frescos curtidos en limón y naranja con cebolla paiteña, tomate y chifles.', 8.50, 'Platos fuertes', '/platos/ceviche-camaron.jpg'),
    ('Colada morada', 'Bebida tradicional andina de harina de maíz negro, mortiño, mora y especias dulces.', 2.50, 'Bebidas', '/platos/colada-morada.jpg'),
    ('Tres leches', 'Bizcocho esponjoso bañado en mezcla de tres leches con crema chantilly y canela.', 3.50, 'Postres Tradicionales', '/platos/tres-leches.jpg'),
    ('Empanadas de viento', 'Empanadas crujientes rellenas de queso fresco espolvoreadas con azúcar.', 3.00, 'Entradas y Picadas', '/platos/empanadas-viento.jpg'),
    ('Bolón de verde con queso', 'Masa de plátano verde majado y dorado relleno de queso manaba, acompañado de café.', 4.25, 'Desayunos', '/platos/bolon-verde.jpg')
) AS v(Nombre, Descripcion, Precio, CategoriaNombre, Imagen)
INNER JOIN dbo.Categorias c ON c.Nombre = v.CategoriaNombre
WHERE NOT EXISTS (SELECT 1 FROM dbo.Platos p WHERE p.Nombre = v.Nombre);



-- 1. ASEGURAR QUE EXISTAN LAS CATEGORÍAS (SIN DUPLICAR)
INSERT INTO dbo.Categorias (Nombre)
SELECT v.Nombre
FROM (VALUES
    ('Entradas y Picadas'),
    ('Desayunos')
) AS v(Nombre)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Categorias c WHERE c.Nombre = v.Nombre);

-- 2. AGREGAR LOS 5 PLATOS NUEVOS (2 ENTRADAS Y 3 DESAYUNOS) SIN DUPLICAR
INSERT INTO dbo.Platos (Nombre, Descripcion, Precio, CategoriaId, Disponible, Imagen)
SELECT v.Nombre, v.Descripcion, v.Precio, c.Id, 1, v.Imagen
FROM (VALUES
    ('Llapingachos con chorizo', 'Tortillas doradas de papa con queso acompañadas de chorizo ambateño, huevo y curtido.', 4.50, 'Entradas y Picadas', '/platos/llapingachos.jpg'),
    ('Patacones con queso', 'Rodajas crujientes de plátano verde frito cubiertas con queso fresco rallado.', 3.25, 'Entradas y Picadas', '/platos/patacones-queso.jpg'),
    ('Tigrillo con huevo frito', 'Plátano verde majado revuelto con huevo, queso manaba y chicharrón crocante.', 4.75, 'Desayunos', '/platos/tigrillo.jpg'),
    ('Mote pillo', 'Mote cocido salteado con huevo revuelto, cebolla blanca, achiote y queso fresco.', 4.00, 'Desayunos', '/platos/mote-pillo.jpg'),
    ('Humita con café pasado', 'Tamal tierno de choclo molido con queso cocido al vapor, servido con café pasado.', 3.50, 'Desayunos', '/platos/humita-cafe.jpg')
) AS v(Nombre, Descripcion, Precio, CategoriaNombre, Imagen)
INNER JOIN dbo.Categorias c ON c.Nombre = v.CategoriaNombre
WHERE NOT EXISTS (SELECT 1 FROM dbo.Platos p WHERE p.Nombre = v.Nombre);
