$(document).ready(function () {
    $("#txtFechaIni").css("width", "100%").kendoDatePicker();
    $("#txtFechaFin").css("width", "100%").kendoDatePicker();

    $("#txtCT").kendoComboBox({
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
    
    $("#btnRegRBS").click(function () {

        modalAjaxRequestGet("/BandejaRBS/addRegistroRBS", "", "", "");

    });

    $("#btnBuscar").click(function () {
        
        if (validDatos()) {
            if (validFecha()) {
                cargarGrid();
            }
        }
    });

    $("#btnExcelNotificacion").click(function () {

        if (validDatosExcel()) {
            if (validFecha()) {
                
                var Id_Persona_Juridica = $('#txtPersonaJuridica').val();
                var Id_Tipo_Suceso = $('#txtTipoSuceso').val();
                var str_fec_ini = $('#txtFechaIni').val();
                var str_fec_fin = $('#txtFechaFin').val();

                var strRuta = ""

                switch (Id_Tipo_Suceso) {
                    case "1":
                        strRuta = "/BandejaSucesoNO/DescargarNotificacionNO?"
                        break;
                    case "2":
                        strRuta = "/BandejaSucesoNO/DescargarNotificacionIDS?"
                        break;
                    case "3":
                        strRuta = "/BandejaSucesoNO/DescargarNotificacionNav?"
                        break;
                    case "4":
                        strRuta = "/BandejaSucesoNO/DescargarNotificacionAga?"
                        break;
                    case "5":
                        strRuta = "/BandejaSucesoNO/DescargarNotificacionIbis?"
                        break;
                }

                strRuta += "Id_Persona_Juridica=" + Id_Persona_Juridica;
                strRuta += "&Id_Tipo_Suceso=" + Id_Tipo_Suceso;
                strRuta += "&str_fec_ini=" + str_fec_ini;
                strRuta += "&str_fec_fin=" + str_fec_fin;
                strRuta += "&tiporeporte=" + true;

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

    $("#grid").on("click", ".k-grid-Editar", function (e) {
        e.preventDefault();


        var grid = $("#grid").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));
                
        modalAjaxRequestGet("/BandejaRBS/addRegistroRBS", "", "", 'Index=' + dataItem.XID_VIGILANCIA_RBS);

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
                url: "/BandejaRBS/ListarVigilanciaRBS",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
                    Id_CT: $('#txtCT').val(),
                    Id_Persona_Juridica: $('#txtPersonaJuridica').val(),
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
                    XID_VIGILANCIA_RBS: { type: "string" },
                    NUMERO_GENERADO: { type: "string" },
                    RAZON_SOCIAL: { type: "string" },
                    XFECHA_INICIO: { type: "string" },
                    XFECHA_FIN: { type: "string" },
                    DESC_GIRO: { type: "string" }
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
        //detailTemplate: kendo.template($("#template").html()), // Define el template para los detalles
        detailInit: detailInit, // Inicializa los detalles
        //height: 400,
        columns: [
            {
                field: "XID_VIGILANCIA_RBS",
                title: "XID_VIGILANCIA_RBS",
                hidden: true
            }, {
                field: "NUMERO_GENERADO",
                title: "NÚMERO GENERADO",
                flex: 1
            }, {
                field: "RAZON_SOCIAL",
                title: "EMPRESA",
                flex: 1
            }, {
                field: "DESC_GIRO",
                title: "GIRO",
                flex: 1
            }, {
                field: "XFECHA_INICIO",
                title: "FECHA INICIO",
                hidden: true
            },{
                field: "XFECHA_FIN",
                title: "FECHA FIN",
                hidden: true
            }, {
                title: "<div align=center>...</div>",
                template: " <div align=center> " +
                            "<a class='btn btn-primary btn-xs k-grid-Editar' data-toggle='tooltip' data-placement='bottom' title='Editar'><span class='fa fa-edit'></span></a> " +
                            "</div>",
                width: 90
            }]
    }).data("kendoGrid");

}

function detailInit(e) {
    var detailRow = e.detailRow;
    var dataItem = e.data;
   
    detailRow.find(".details").remove();

    $.ajax({
        url: "/BandejaRBS/ListarLibroRBS",
        type: 'POST',
        data: { Index: dataItem.XID_VIGILANCIA_RBS },
        dataType: 'json',
        success: function (response) {
            
            var container = $("<div class='details'></div>").appendTo(detailRow.find("td.k-detail-cell"));

            response.l_Libro_RBS.forEach(function (item) {
                
                var detailItem = $("<div class='detail-section'></div>").appendTo(container);

                detailItem.append("<h3 class='detail-title'>" + item.TITULO + "</h3>");
                detailItem.append("<p class='detail-description justificado'>" + item.DESCRIPCION + "</p>");
                detailItem.append("<a href='" + item.URL_BOTON_01 + response.Index + "' class='k-button k-primary'>" + item.DESC_BOTON_01 + "</a>");

                if (item.URL_BOTON_02) { 
                    var button = $("<a href='" + item.URL_BOTON_02 + response.Index + "' class='k-button k-primary'>" + item.DESC_BOTON_02  + "</a>");
                    detailItem.append(button);
                }
                detailItem.append("<hr class='detail-divider' />");
            });
        },
        error: function (xhr, status, error) {
            console.error("Error al cargar detalles: " + error);
        }
    });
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

function validDatosExcel() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#txtTipoSuceso").data("kendoComboBox").value() == null || $("#txtTipoSuceso").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="txtTipoSuceso_listbox"]').parents("span").addClass("valError");
        objData.push({ "txtTipoSuceso": [{ ErrorMessage: "Debe seleccionar un Tipo de Suceso" }] })
    }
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
        $("#divError").html('<strong>No se puede descargar</strong><ul id="ulListaError"></ul>');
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