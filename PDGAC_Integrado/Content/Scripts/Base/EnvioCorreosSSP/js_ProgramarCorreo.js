$(document).ready(function () {


    cargarCorreos();

    $("#addColaborador").click(function () {
        if ($('#DESTINATARIO_COPIA').val() == "") {
            bootbox.alert("Debe ingresar un destinatario (Cc)");
        }
        else {
            var grid = $("#gridCorreo").data("kendoGrid").dataSource.data();
            var cont = 0;
            var conta = 0;
            $.each(grid, function (index, item) {
                if ($.trim(item.CORREO.toUpperCase()) == $.trim($("#DESTINATARIO_COPIA").val().toUpperCase())) {
                    cont = cont + 1;
                }
            });

            if (cont > 0) {
                bootbox.alert("El correo ya esta agregado");
            }
            else {

                $("#gridCorreo")
                        .data("kendoGrid")
                        .dataSource
                        .insert({
                            XID_CORREO_PROCESO_DGAC: "",
                            CORREO: $("#DESTINATARIO_COPIA").val().toLowerCase()
                        });

                $("#DESTINATARIO_COPIA").val('');
                


            }
        }
    });

    $("#GuardarCorreo").click(function () {
        if (validDatos()) {
            SaveColaborador();
        }
        
    });

    $("#gridCorreo").on("click", ".k-grid-EliminarCorreo", function (e) {
        e.preventDefault();
        var grid = $("#gridCorreo").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));
        //var itemData = grid.dataItem(grid.select());

        bootbox.confirm("¿Está seguro de eliminar el correo " + dataItem.CORREO + " ?", function (res) {
            if (res) {
                grid.dataSource.remove(dataItem);

            }
        });

    });

});

function cargarCorreos() {

    $("#gridCorreo").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/EnvioCorreosSSP/ListarCorreo",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ Index: $('#XID_PROCESO_DGAC').val() });
            }
        },
        schema: {
            data: "l_CORREO",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_CORREO_PROCESO_DGAC: { type: "string" },
                    CORREO: { type: "string" }

                }
            }
        }

    });

    var grid = $("#gridCorreo").kendoGrid({

        dataSource: dataSource,
        selectable: true,
        columns: [
            {
                field: "XID_CORREO_PROCESO_DGAC",
                title: "XID_CORREO_PROCESO_DGAC",
                hidden: true
            }, {
                field: "CORREO",
                title: "CORREO",
                flex: 1
            }, {
                title: "<div align=center>ACCIONES</div>",
                template: " <div align=center> " +
                            "<a class='btn btn-danger btn-xs k-grid-EliminarCorreo' data-toggle='tooltip' data-placement='bottom' title='Eliminar Destinatario'><span class='glyphicon glyphicon-trash'></span></a> " +
                            "</div>",
                width: 100
            }
        ]
    }).data("kendoGrid");

}


function SaveColaborador() {
    var cont = 0;
    var dataGridInspector = $("#gridCorreo").data("kendoGrid").dataSource.data();

    $.each(dataGridInspector, function (index, item) {
        cont++;
    });

    if (cont == 0) {
        bootbox.alert("Debe ingresar un destinatario en la tabla");
    }
    else {
                
        var T_GEND_CORREO_PROCESO_DGAC = {
            XID_CORREO_PROCESO_DGAC: "",
            DESTINATARIO: $("#DESTINATARIO").val(),
            FLG_PRINCIPAL: 1,
            XID_PROCESO_DGAC: $("#XID_PROCESO_DGAC").val()
        }

        var ListColaborador = [];
        var gridColaborador = $("#gridCorreo").data("kendoGrid").dataSource.data();

        $.each(gridColaborador, function (index, item) {

            var T_GEND_CORREO_PROCESO_DGAC = {
                XID_CORREO_PROCESO_DGAC: item.XID_CORREO_PROCESO_DGAC,
                CORREO: item.CORREO,
                FLG_PRINCIPAL: 0,
                XID_PROCESO_DGAC: $("#XID_PROCESO_DGAC").val()
            }

            ListColaborador.push(T_GEND_CORREO_PROCESO_DGAC);
        });
        console.log(ListColaborador);

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/EnvioCorreosSSP/SaveColaborador',
            type: 'POST',
            data: JSON.stringify({ objCorreo: T_GEND_CORREO_PROCESO_DGAC, objCompartidos: ListColaborador }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorColaborador", "ulListaErrorColaborador", data.errores);
                } else {

                    $("#contenedor").modal('hide');

                }

                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
            desbloqObject();
        });
    }
}

function validDatos() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#DESTINATARIO").val().trim() == "") {
        flg = false;
        objData.push({ "DESTINATARIO": [{ ErrorMessage: "Debe ingresar al destinatario que recepcionará el correo" }] })
    }
    if (flg) {
        $("#divErrorColaborador").hide();
    }
    else {
        $("#divErrorColaborador").html('<strong>No se puede grabar</strong><ul id="ulListaErrorColaborador"></ul>');
        errorAddJS("divErrorColaborador", "ulListaErrorColaborador", objData)
    }

    return flg;
}
