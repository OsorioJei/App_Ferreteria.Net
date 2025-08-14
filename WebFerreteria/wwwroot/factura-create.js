
function relleno() {
    <script>
            // Cuando se selecciona un cliente, cargar los pedidos de ese cliente
        document.getElementById('ClienteId').addEventListener('change', function () {
            var clienteId = this.value;
        var pedidoSelect = document.getElementById('PedidoId');

        pedidoSelect.innerHTML = '<option value="" disabled selected>Cargando...</option>';
        pedidoSelect.disabled = true;

        fetch('/Facturas/GetPedidosPorCliente?clienteId=' + clienteId)
                        .then(response => response.json())
                .then(data => {
            pedidoSelect.innerHTML = '<option value="" disabled selected>Elija la fecha del pedido</option>';

                    if (data && data.length > 0) {
            data.forEach(pedido => {
                const option = document.createElement('option');
                option.value = pedido.pedidoId;
                option.text = new Date(pedido.fechaPedido).toLocaleDateString() + ' - ' + pedido.estado;

                option.setAttribute('data-producto', pedido.productoNombre);
                option.setAttribute('data-cantidad', pedido.cantidad);
                option.setAttribute('data-valor', pedido.valorUnitario);
                option.setAttribute('data-entrega', pedido.observacion);

                pedidoSelect.appendChild(option);
            });
                    } else {
            pedidoSelect.innerHTML = '<option value="" disabled selected>No hay pedidos</option>';
                    }

        pedidoSelect.disabled = false;
        M.FormSelect.init(pedidoSelect); // Si usas Materialize
                })
                .catch(error => {
            console.error('Error cargando pedidos:', error);
        pedidoSelect.innerHTML = '<option value="" disabled selected>Error al cargar</option>';
        pedidoSelect.disabled = false;
                });
        });


        // Cuando selecciona un pedido, llenar los campos
        document.getElementById('PedidoId').addEventListener('change', function () {
            var selectedOption = this.options[this.selectedIndex];

        var producto = selectedOption.getAttribute('data-producto') || '';
        var cantidad = parseFloat(selectedOption.getAttribute('data-cantidad')) || 0;
        var valor = parseFloat(selectedOption.getAttribute('data-valor')) || 0;
        var subtotal = cantidad * valor;
        var observacion = selectedOption.getAttribute('data-entrega') || '';


        document.getElementById('ProductoNombre').value = producto;
        document.getElementById('Cantidad').value = cantidad;
        document.getElementById('ValorUnitario').value = valor.toFixed(2);
        document.getElementById('Subtotal').value = subtotal.toFixed(2);
        document.getElementById('Observacion').value = observacion;
        });

    </script>

}

function validarValor() {
    <script>
        document.querySelector('form').addEventListener('submit', function (e) {
            // Obtener valores numéricos de los campos
            const montoTotal = parseFloat(document.getElementById('MontoTotal').value) || 0;
        const subtotal = parseFloat(document.getElementById('Subtotal').value) || 0;

        // Comparar los valores
        if (montoTotal !== subtotal) {
            e.preventDefault(); // Detiene el envío del formulario

        // Mostrar alerta o mensaje
        // alert('El valor total no coincide con el subtotal. No se puede guardar.');

        // También puedes usar un mensaje más moderno con Materialize:
        M.toast({html: 'El valor total no coincide con el subtotal', classes: 'red darken-1' });

        return false;
            }
        });
    </script>

}