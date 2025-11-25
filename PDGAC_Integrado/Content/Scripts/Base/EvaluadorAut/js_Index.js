$(document).ready(function () {
    $(window).load(function () {

        $("#STR_NOMBRE_EVALUADOR_AUT").focus();

        $("#L_AreaEvaluadora").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
                cargarGridEvaluadorAUt();
            }
        });


        cargarGridEvaluadorAUt();

        $("#btnBuscarEvaluador").click(function () {
            cargarGridEvaluadorAUt();

        });

        $("#btnLimpiarEvaluador").click(function () {
            $("#STR_NOMBRE_EVALUADOR_AUT").val('');
            $("#STR_NOMBRE_EVALUADOR_AUT").focus();
            $("#L_AreaEvaluadora").data("kendoComboBox").value('');
            cargarGridEvaluadorAUt();
        });



        $("#addNewEvaluador").click(function () {

            var url = $(this).attr('data-url');
            var divModal = $(this).attr('data-div');
            var divContenedor = $(this).attr('data-contenedor');

            var seccionModal = ".seccionModal";
            var seccionContenedor = ".contenedor";

            if (divModal) {
                seccionModal = "#" + divModal;
            }

            if (divContenedor) {
                seccionContenedor = "#" + divContenedor;
            }

            $.ajax({
                url: url,
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    desbloqObject();
                    $(seccionModal).html(data);
                    $(seccionContenedor).modal('show');
                }
            });

        });

        $("#addModifyEvaluador").click(function () {


            var dataDetalleColorOjo = $("#gridEvaluadorAut").data("kendoGrid");
            var itemDataColorOjo = dataDetalleColorOjo.dataItem(dataDetalleColorOjo.select());
            if (itemDataColorOjo != undefined) {

                var url = $(this).attr('data-url') + '?Index=' + itemDataColorOjo.XID_AUTOR_EVALUACION_AUT;
                var divModal = $(this).attr('data-div');
                var divContenedor = $(this).attr('data-contenedor');

                var seccionModal = ".seccionModal";
                var seccionContenedor = ".contenedor";

                if (divModal) {
                    seccionModal = "#" + divModal;
                }

                if (divContenedor) {
                    seccionContenedor = "#" + divContenedor;
                }

                $.ajax({
                    url: url,
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        desbloqObject();
                        $(seccionModal).html(data);
                        $(seccionContenedor).modal('show');
                    }
                });

            }
            else {
                bootbox.alert("Seleccione un registro de la tabla");
            }


        });


    });
});

function _GetInfoColaborador(xid_usuario) {
    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/EvaluadorAut/GetColaborador',
        type: 'POST',
        data: JSON.stringify({ xid_usuario: xid_usuario }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {

            console.log(data);
            $("#nomAccount").html(data.o_GENM_TRABAJADOR.NOMBRE_COMPLETO);
            $("#DirecAccount").html(data.o_GENM_TRABAJADOR.DIRECCION_MTC);
            $("#CoordiAccount").html(data.o_GENM_TRABAJADOR.COORDINACION_TECNICA);
            $("#CargoAccount").html(data.o_GENM_TRABAJADOR.CARGO);
            $("#EspecAccount").html(data.o_GENM_TRABAJADOR.ESPECIALIDAD);
            $("#CorreoAccount").html(data.o_GENM_TRABAJADOR.CORREO_TRABAJADOR);
            $("#imgAccount").attr("src", "data:image/png;base64," + data.o_GENM_TRABAJADOR.ARCHIVO_FOTO);

            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
        desbloqObject();
    });
}

function cargarGridEvaluadorAUt() {

    $("#gridEvaluadorAut").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/EvaluadorAut/ListarAutorEvaluador",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
                    Id_AreaEvaluacionAUT: $.trim($("#L_AreaEvaluadora").data("kendoComboBox").value()),
                    Str_Usuario: $("#STR_NOMBRE_EVALUADOR_AUT").val(),
                    page: options.page,
                    pageSize: options.pageSize
                });
            }
        },
        schema: {
            data: "l_GENM_AUTOR_EVALUACION_AUT",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_AUTOR_EVALUACION_AUT: { type: "string" },
                    XID_AREA_EVALUACION_AUT: { type: "string" },
                    DESC_AREA_EVALUACION_AUT: { type: "string" },
                    LOGIN: { type: "string" },
                    NOMBRE_EVALUADOR_AUT: { type: "string" },
                    FEC_REG: { type: "Date" }

                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridEvaluadorAut").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "simple",
        //height: 400,
        columns: [
            {
                field: "XID_AUTOR_EVALUACION_AUT",
                title: "XID_AUTOR_EVALUACION_AUT",
                hidden: true
            }, {
                field: "XID_AREA_EVALUACION_AUT",
                title: "XID_AREA_EVALUACION_AUT",
                hidden: true
            }, {
                field: "LOGIN",
                title: "LOGIN",
                hidden: true
            }, {
                field: "DESC_AREA_EVALUACION_AUT",
                title: "AREA EVALUADORA",
                width: 300
            }, {
                field: "NOMBRE_EVALUADOR_AUT",
                title: "EVALUADOR",
                flex: 1
            }, {
                field: "FEC_REG",
                title: "F. INICIO",
                width: 200,
                format: "{0:dd/MM/yyyy HH:mm:ss tt}"
            }]
    }).data("kendoGrid");

}