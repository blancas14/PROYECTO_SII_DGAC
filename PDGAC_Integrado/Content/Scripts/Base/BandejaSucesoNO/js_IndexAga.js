$(document).ready(function () {
    $("#txtFechaIni").css("width", "100%").kendoDatePicker();
    $("#txtFechaFin").css("width", "100%").kendoDatePicker();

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

    $("#btnVerSuceso").click(function () {


        var dataDetalle = $("#grid").data("kendoGrid");
        var itemDatadetalle = dataDetalle.dataItem(dataDetalle.select());
        if (itemDatadetalle != undefined) {

            var urlx = '/NotificacionObligatoria/IndexAga';

            var url = urlx + '?Index=' + itemDatadetalle.XID_SUCESO_NO;

            

            window.location = url;

        }
        else {
            bootbox.alert("Seleccione un registro de la tabla");
        }


    });

    $("#btnBuscar").click(function () {

        if (validDatos()) {
            if (validFecha()) {
                cargarGrid();
            }
        }
    });

    $("#btnExcelNotificacion").click(function () {

        if (validDatos()) {
            if (validFecha()) {

                var Id_Persona_Juridica = $('#txtPersonaJuridica').val();
                var Id_Tipo_Suceso = $('#ID_TIPO_SUCESO_NO').val();
                var str_fec_ini = $('#txtFechaIni').val();
                var str_fec_fin = $('#txtFechaFin').val();

                var strRuta = "/BandejaSucesoNO/DescargarNotificacionAga?"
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

        bootbox.confirm("<b>¿Desea eliminar el suceso " + dataItem.DESC_TIPO_SUCESO + ": " + dataItem.NUMERO_GENERADO + "?</b>", function (res) {
            if (res) {

                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/BandejaSucesoNO/SaveBajaAgaNO',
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

    $("#grid").on("click", ".k-grid-EnviarNO", function (e) {
        e.preventDefault();


        var grid = $("#grid").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));

        var T_GENM_SUCESO = {
            DESC_TIPO_SUCESO: dataItem.DESC_TIPO_SUCESO,
            NUMERO_GENERADO: dataItem.NUMERO_GENERADO,
            RAZON_SOCIAL: dataItem.RAZON_SOCIAL,
            XID_SUCESO_NO: dataItem.XID_SUCESO_NO,
            ID_TIPO_SUCESO_NO: dataItem.ID_TIPO_SUCESO_NO
        }

        console.log(dataItem.XID_SUCESO_NO);

        bootbox.confirm("<b>¿Desea enviar el suceso " + dataItem.DESC_TIPO_SUCESO + ": " + dataItem.NUMERO_GENERADO + " a la DGAC?</b>", function (res) {
            if (res) {

                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/BandejaSucesoNO/SaveEnvioNO',
                    type: 'POST',
                    data: JSON.stringify({ o_Suceso_NO: T_GENM_SUCESO }),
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

    $("#grid").on("click", ".k-grid-DescargarRpt", function (e) {
        e.preventDefault();

        var grid = $("#grid").data("kendoGrid");
        var itemData = grid.dataItem($(this).closest("tr"));
        console.log(itemData);
        if (itemData != null) {

            var strRuta = "/BandejaSucesoNO/DownloadDocumento?"
            strRuta += "Index=" + itemData.XID_SUCESO_NO + "&In_Tipo_Suceso=" + itemData.ID_TIPO_SUCESO_NO;
            window.open(strRuta);
        }

    });


});

function cargarGrid() {

    $("#grid").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/BandejaSucesoNO/ListaSucesoNO",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
                    Id_Persona_Juridica: $('#txtPersonaJuridica').val(),
                    Id_Tipo_Suceso: $('#ID_TIPO_SUCESO_NO').val(),
                    str_fec_ini: $('#txtFechaIni').val(),
                    str_fec_fin: $('#txtFechaFin').val(),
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
                    XID_SUCESO_NO: { type: "string" },
                    NUMERO_GENERADO: { type: "string" },
                    ID_TIPO_SUCESO_NO: { type: "string" },
                    RAZON_SOCIAL: { type: "string" },
                    XFECHA_SUCESO: { type: "string" },
                    NRO_MATRICULA: { type: "string" },
                    DESC_TIPO_SUCESO: { type: "string" },
                    NOMBRE_NOTIFICADOR: { type: "string" },
                    OBS_SUCESO: { type: "string" },
                    FLG_ENVIADO: { type: "string" },
                    FECHA_REGISTRO: { type: "string" },
                    FECHA_ENVIADO: { type: "string" }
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
                field: "XID_SUCESO_NO",
                title: "XID_SUCESO_NO",
                hidden: true
            }, {
                field: "NUMERO_GENERADO",
                title: "NÚMERO GENERADO",
                width: 160
            }, {
                field: "ID_TIPO_SUCESO_NO",
                title: "ID_TIPO_SUCESO_NO",
                flex: 1,
                hidden: true
            }, {
                field: "DESC_TIPO_SUCESO",
                title: "TIPO SUCESO",
                flex: 1,
                hidden: true
            }, {
                field: "RAZON_SOCIAL",
                title: "EMPRESA",
                flex: 1,
                hidden: true
            }, {
                field: "XFECHA_SUCESO",
                title: "FECHA SUCESO",
                width: 130
            }, {
                field: "NRO_MATRICULA",
                title: "MATRÍCULA",
                width: 100
            }, {
                field: "OBS_SUCESO",
                title: "DESCRIPCIÓN",
                flex: 1
            }, {
                field: "FECHA_REGISTRO",
                title: "FECHA REGISTRO",
                hidden: true
            }, {
                field: "NOMBRE_NOTIFICADOR",
                title: "USUARIO",
                flex: 1
            }, {
                field: "FLG_ENVIADO",
                title: "FLG_ENVIADO",
                hidden: true
            }, {
                field: "FECHA_ENVIADO",
                title: "ESTADO DEL ENVÍO",
                template: "# if (FLG_ENVIADO == 0) {# <span class='badge badge-danger'>Por enviar</span> # } else {# <span class='badge badge-success'>Enviado #: FECHA_ENVIADO #</span> #} #",
                flex: 1
            }, {
                title: "<div align=center>ACCIONES</div>",
                template: " <div align=center> " +
                            "# if (FLG_ENVIADO == 0) {#" +
                            "<a class='btn btn-danger btn-xs k-grid-EliminarNO' data-toggle='tooltip' data-placement='bottom' title='Eliminar Suceso'><span class='glyphicon glyphicon-trash'></span></a>" + "&nbsp;" +
                            "<a class='btn btn-success btn-xs k-grid-EnviarNO' data-toggle='tooltip' data-placement='bottom' title='Enviar Suceso'><span class='glyphicon glyphicon-envelope'></span></a>" +
                            "#} else {# <a class='btn btn-default btn-xs k-grid-DescargarRpt' data-toggle='tooltip' data-placement='bottom' title='Descargar Reporte'><span class='fa fa-file-pdf-o fa-2x'></span></a> #} #" +
                            "</div>",
                width: 90
            }]
    }).data("kendoGrid");

}

function validDatos() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#txtFechaIni").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#txtFechaIni").parents("span").addClass("valError");
        objData.push({ "txtFechaIni": [{ ErrorMessage: "Debe ingresar una fecha inicio valida" }] })
    }
    if ($("#txtFechaFin").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#txtFechaFin").parents("span").addClass("valError");
        objData.push({ "txtFechaFin": [{ ErrorMessage: "Debe ingresar una fecha fin valida" }] })
    }

    if (flg) {
        $("#divError").hide();
    }
    else {
        $("#divError").html('<strong>No se puede grabar</strong><ul id="ulListaError"></ul>');
        errorAddJS("divError", "ulListaError", objData)
    }

    return flg;
}

function validFecha() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#txtFechaIni").data("kendoDatePicker").value() > $("#txtFechaFin").data("kendoDatePicker").value()) {
        flg = false;
        $("#txtFechaFin").parents("span").addClass("valError");
        objData.push({ "txtFechaFin": [{ ErrorMessage: "La Fecha Fin no dene ser menor que la Fecha Inicio" }] })
    }

    if (flg) {
        $("#divError").hide();
    }
    else {
        $("#divError").html('<strong>No se puede grabar</strong><ul id="ulListaError"></ul>');
        errorAddJS("divError", "ulListaError", objData)
    }

    return flg;
}

