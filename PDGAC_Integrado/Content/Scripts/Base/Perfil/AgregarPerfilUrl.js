$(document).ready(function () {
    cargarGridPerfilUrl();

    $("#GridPerfilUrl").on("click", ".k-grid-EliminarPerfilUrl", function (e) {
        e.preventDefault();
        var grid = $("#GridPerfilUrl").data("kendoGrid");
        var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));
        
        var T_GEND_PERFIL_URL = {
            XID_PERFIL_URL: dataItem.XID_PERFIL_URL,
            ID_USUARIO_ACT: null,
            FEC_ACT: null
        }

        bootbox.confirm("<b>¿Esta seguro que desea eliminar el registro?. ¡Este procedimiento es irreversible!.</b>", function (res) {
            if (res) {

                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/Perfil/SavePerfilUrl',
                    type: 'POST',
                    data: JSON.stringify({ objModelo: T_GEND_PERFIL_URL }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        console.log(data);
                        if (!data.rpta) {
                            errorAddModelo("divErrorPerfilUrl", "ulListaPerfilUrl", data.errores);
                        } else {
                            $("body").find("#GridPerfilUrl").data('kendoGrid').dataSource.page(1);
                        }

                        desbloqObject();

                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    console.log("Request Failed: " + err);
                    desbloqObject();
                });
            }
        });
    });
});

$("#btnAgregarPerfilUrl").bind("click", function () {

    if (validDatosPerfilUrl()){   

        var T_GEND_PERFIL_URL = {
            XPERFIL: $("#XPERFIL").val(),
            DESCRIPCION: $("#DESCRIPCION").val(),
            ID_USUARIO_REG: null,
            FEC_REG: null
        }

        console.log(T_GEND_PERFIL_URL);

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/Perfil/SavePerfilUrl',
            type: 'POST',
            data: JSON.stringify({ objModelo: T_GEND_PERFIL_URL }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorPerfilUrl", "ulListaErrorPerfilUrl", data.errores);
                } else {
                    $("body").find("#GridPerfilUrl").data('kendoGrid').dataSource.read();
                    $("body").find("#GridPerfilUrl").data('kendoGrid').refresh();
                }

                $("#DESCRIPCION").val("");
                desbloqObject();

            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
            desbloqObject();
        });

    }
});


function cargarGridPerfilUrl() {
    $("#GridPerfilUrl").html('');
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/Perfil/ListarPerfilUrl",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objPerfil: $('#XPERFIL').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_PERFIL_URL",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_PERFIL_URL: { type: "string" },
                    DESCRIPCION: { type: "string" },
                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });
    console.log(dataSource);

    var grid = $("#GridPerfilUrl").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        columns: [
            {
                field: "XID_PERFIL_URL",
                title: "XID_PERFIL_URL",
                hidden: true
            }, {
                field: "DESCRIPCION",
                title: "DESCRIPCION"
            }, {
                title: "<div align=center>ELIMINAR</div>",
                template: "<div align=center> " +
                          "<a class='btn btn-primary btn-xs k-grid-EliminarPerfilUrl' data-toggle='tooltip' data-placement='bottom' title='Eliminar Perfil Url'><span class='glyphicon glyphicon-trash'></span></a> " +
                          "</div>",
                width: 100
            }]
    }).data("kendoGrid");

}

function validDatosPerfilUrl() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#DESCRIPCION").val == "") {
        flg = false;
        objData.push({ "DESCRIPCION": [{ ErrorMessage: "Debe seleccionar el tipo de modelo de aeronave" }] })
    }

    if (flg) {
        $("#divErrorAeronave").hide();
    }
    else {
        $("#divErrorAeronave").html('<strong>No se puede grabar</strong><ul id="ulListaErrorAeronave"></ul>');
        errorAddJS("divErrorAeronave", "ulListaErrorAeronave", objData)
    }

    return flg;
}