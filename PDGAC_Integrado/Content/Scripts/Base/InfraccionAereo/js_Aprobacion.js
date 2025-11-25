$(document).ready(function () {
    $("#btnAceptarRegistroInfraccion").click(function () {
        var url = $(this).attr('data-url');

        bootbox.confirm("¿Estas seguro de Aprobar un nuevo registro de Expediente?", function (result) {
            if (result) {

                var id = $("#XID_INFRACCION").val();
                console.log(id);
                
                console.log(url);
                $.ajax({
                    url: url,
                    data: {xid_infraccion:id},
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        console.log(data);
                        if (!data.rpta) {
                            errorAddModelo("divErrorAprobacion", "ulListaAprobacion", data.errores);
                        } else {
                            $("#contenedor").modal('hide');
                            cargarGridInfraccion();
                        }

                        desbloqObject();
                       
                    }
                });
            }
        });
        

    });
});