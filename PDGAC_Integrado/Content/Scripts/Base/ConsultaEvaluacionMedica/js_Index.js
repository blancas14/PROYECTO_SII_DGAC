$(document).ready(function () {
    $(window).load(function () {

        $("#txtTipoDocumento").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                // selectedIndex of -1 indicates custom value
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            },
        });

        cargarPaciente();

        $("#btnBuscarPaciente").submit(function (e) {
            e.preventDefault();
            cargarPaciente();

        });

        $("#btnLimpiarPaciente").click(function () {
            $("#txtNumeroDocumento").val('');
            $("#txtTipoDocumento").data("kendoComboBox").value('');
            $("#txtApellidos").val('');
            $("#txtNombres").val('');

            cargarPaciente();
        });


        $("#addViewEvaluacionMedica").click(function () {


            var dataDetallePaciente = $("#gridPaciente").data("kendoGrid");
            var itemDataPaciente = dataDetallePaciente.dataItem(dataDetallePaciente.select());
            if (itemDataPaciente != undefined) {

                var url = $(this).attr('data-url') + '?Index=' + itemDataPaciente.XID_PACIENTE;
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

function cargarPaciente() {

    $("#gridPaciente").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/ConsultaEvaluacionMedica/ListarPaciente",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objTipoDocumento: $('#txtTipoDocumento').val(), objNumeroDocumento: $('#txtNumeroDocumento').val(), objApellidos: $('#txtApellidos').val(), objNombres: $('#txtNombres').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_GENM_PACEINTE",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_PACIENTE: { type: "string" },
                    PAC_APELLIDO_PATERNO: { type: "string" },
                    PAC_APELLIDO_MATERNO: { type: "string" },
                    PAC_NOMBRES: { type: "string" },
                    DES_TIPO_DOCUMENTO: { type: "string" },
                    PAC_NUMERO_DOCUMENTO: { type: "string" },
                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridPaciente").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: true,
        //height: 400,
        columns: [
            {
                field: "XID_PACIENTE",
                title: "ID_PACIENTE",
                hidden: true
            }, {
                field: "PAC_APELLIDO_PATERNO",
                title: "APELLIDO PATERNO",
                flex: 1
            }, {
                field: "PAC_APELLIDO_MATERNO",
                title: "APELLIDO MATERNO",
                flex: 1
            }, {
                field: "PAC_NOMBRES",
                title: "NOMBRES",
                flex: 1
            }, {
                field: "DES_TIPO_DOCUMENTO",
                title: "TIPO DOCUMENTO",
                flex: 1
            }, {
                field: "PAC_NUMERO_DOCUMENTO",
                title: "NUMERO DOCUMENTO",
                flex: 1
            }]
    }).data("kendoGrid");

}