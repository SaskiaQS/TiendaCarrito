# Pruebas basicas del sistema

## Prueba 1: listado de productos

1. Abrir la pagina principal.
2. Verificar que aparecen los productos.
3. Verificar que cada producto muestra nombre, descripcion, precio, stock e imagen.

Resultado esperado: los productos se muestran correctamente.

## Prueba 2: registro de usuario

1. Entrar a Registro.
2. Cargar nombre, correo y contrasena.
3. Presionar Registrarse.

Resultado esperado: el usuario queda registrado y puede iniciar sesion.

## Prueba 3: inicio de sesion

1. Entrar a Iniciar sesion.
2. Cargar correo y contrasena.
3. Presionar Entrar.

Resultado esperado: el sistema muestra el nombre del usuario en el menu.

## Prueba 4: carrito de compras

1. Entrar a productos.
2. Agregar un producto al carrito.
3. Aumentar y disminuir cantidad.
4. Eliminar un producto.

Resultado esperado: el carrito actualiza cantidades, subtotal, impuesto y total.

## Prueba 5: pago simulado

1. Agregar productos al carrito.
2. Presionar Finalizar compra.
3. Seleccionar forma de pago.
4. Confirmar pago.

Resultado esperado: se genera un pedido y el carrito queda vacio.

## Prueba 6: historial de compras

1. Iniciar sesion con un usuario.
2. Entrar a Mis compras.
3. Ver el detalle de un pedido.

Resultado esperado: el usuario puede ver sus pedidos.

## Prueba 7: panel administrador

1. Iniciar sesion con admin@tienda.com y contrasena 123456.
2. Entrar a Panel admin.
3. Gestionar productos.
4. Gestionar pedidos.
5. Cambiar estado de un pedido.

Resultado esperado: el administrador puede modificar productos y pedidos.