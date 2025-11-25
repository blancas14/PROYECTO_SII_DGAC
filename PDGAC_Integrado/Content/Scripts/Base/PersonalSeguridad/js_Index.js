$(document).ready(function () {
    
    $("#txtPersonaJuridica").kendoComboBox({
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
        }
    });

    cargarGrid();

    $("#btnVerCertificado").click(function () {


        var dataDetalle = $("#grid").data("kendoGrid");
        var itemDatadetalle = dataDetalle.dataItem(dataDetalle.select());
        if (itemDatadetalle != undefined) {

            var urlx = '/PersonalSeguridad/PersonalSeg';

            var url = urlx + '?Index=' + itemDatadetalle.XID_USUARIO;

            bloquoteObject();

            window.location = url;

        }
        else {
            bootbox.alert("Seleccione un registro de la tabla");
        }


    });

    $("#btnBuscar").click(function () {

        if (validDatos()) {
                cargarGrid();
        }
    });

    $("#btnExcelNotificacion").click(function () {

        if (validDatos()) {
            if (validFecha()) {

                var Id_Persona_Juridica = $('#txtPersonaJuridica').val();
                var Id_Tipo_Suceso = $('#txtTipoSuceso').val();
                var str_fec_ini = $('#txtFechaIni').val();
                var str_fec_fin = $('#txtFechaFin').val();

                var strRuta = "/BandejaSucesoNO/DescargarNotificacionNO?"
                strRuta += "Id_Persona_Juridica=" + Id_Persona_Juridica;
                strRuta += "&Id_Tipo_Suceso=" + Id_Tipo_Suceso;
                strRuta += "&str_fec_ini=" + str_fec_ini;
                strRuta += "&str_fec_fin=" + str_fec_fin;

                window.open(strRuta);

            }
        }
    });

    $("#grid").on("click", ".k-grid-EliminarNO", function (e) {
        e.preventDefault();


        var grid = $("#grid").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));

        console.log(dataItem.XID_SUCESO_NO);

        bootbox.confirm("¿Desea eliminar el suceso " + dataItem.DESC_TIPO_SUCESO + ": " + dataItem.NUMERO_GENERADO + "?", function (res) {
            if (res) {

                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/BandejaSucesoNO/SaveBajaNO',
                    type: 'POST',
                    data: JSON.stringify({ Index: dataItem.XID_SUCESO_NO }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divError", "ulListaError", data.errores);
                        } else {
                            cargarGrid();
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

function cargarGrid() {

    $("#grid").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/PersonalSeguridad/ListaPersonal",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
                    Id_Persona_Juridica: $('#txtPersonaJuridica').val(),
                    In_Nombre: $('#NOMBRE_COMPLETO').val(),
                    page: options.page,
                    pageSize: options.pageSize
                });
            }
        },
        schema: {
            data: "l_Lista",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_USUARIO: { type: "string" },
                    XPERSONANATURAL: { type: "string" },
                    ID_PERSONA_NATURAL: { type: "string" },
                    ID_PERSONA_JURIDICA: { type: "string" },
                    NOMBRE_COMPLETO: { type: "string" },
                    TIPO_DOCUMENTO: { type: "string" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#grid").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "simple",
        //height: 400,
        columns: [
            {
                field: "XID_USUARIO",
                title: "XID_USUARIO",
                hidden: true
            }, {
                field: "XPERSONANATURAL",
                title: "XPERSONANATURAL",
                hidden: true
            }, {
                field: "ID_PERSONA_NATURAL",
                title: "ID_PERSONA_NATURAL",
                hidden: true
            }, {
                field: "ID_PERSONA_JURIDICA",
                title: "ID_PERSONA_JURIDICA",
                hidden: true
            }, {
                field: "NOMBRE_COMPLETO",
                title: "NOMBRES",
                flex: 1
            }, {
                field: "TIPO_DOCUMENTO",
                title: "TIPO DOCUMENTO",
                flex: 1
            }]
    }).data("kendoGrid");

}

function validDatos() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;


    if (flg) {
        $("#divError").hide();
    }
    else {
        $("#divError").html('<strong>No se puede grabar</strong><ul id="ulListaError"></ul>');
        errorAddJS("divError", "ulListaError", objData)
    }

    return flg;
}
