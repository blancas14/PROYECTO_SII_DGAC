$(document).ready(function () {

    $("#txtFechaIni").css("width", "100%").kendoDatePicker();
    $("#txtFechaFin").css("width", "100%").kendoDatePicker();

    $("#ID_DIRECCION_MTC_RRHH").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#ID_DIRECCION_MTC_RRHH").data("kendoComboBox").value()) != "" && $("#ID_DIRECCION_MTC_RRHH").data("kendoComboBox").value() != null)
                {

                    $.ajax({
                        datatype: 'json',
                        url: '/InformeOACI/GetCoordinacion',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Direccion: $.trim($("#ID_DIRECCION_MTC_RRHH").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorReporte", "ulListaErrorReporte", data.errores);
                            } else {

                                var l_Coordinacion = data.data;

                                var lObjeto = [];
                                var multiselect = $("#ID_COORDINACION_TECNICA_RRHH").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);

                                $.each(l_Coordinacion, function (index, value) {
                                    var Objeto = {
                                        value: value.ID_COORDINACION_TECNICA,
                                        text: value.DESCRIPCION
                                    }
                                    lObjeto.push(Objeto);
                                });

                                multiselect = $("#ID_COORDINACION_TECNICA_RRHH").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);

                            }
                            desbloqObject();

                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });

                }
                else {
                    var lObjeto = [];
                    var multiselect = $("#ID_COORDINACION_TECNICA_RRHH").data("kendoComboBox");
                    multiselect.setDataSource(lObjeto);
                    multiselect.value([]);
                }
            }
        }
    });

    $("#ID_COORDINACION_TECNICA_RRHH").css("width", "100%").kendoComboBox({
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

    $('#NOMBRE_COMPLETO').typeahead({
        source: function (query, process) {
            return $.getJSON(
                '/InformeOACI/SearchPersonal',
                { In_Criterio: query },
                function (data) {
                    var dato = [];
                    $.each(data.l_Autocomplete, function (index, item) {
                        dato.push({
                            NOMBRE_COMPLETO: item.NOMBRE_COMPLETO,
                            XID_PERSONA_NATURAL: item.XID_PERSONA_NATURAL
                        });
                    });
                    return process(dato);

                });
        },
        displayText: function (item) { return item.NOMBRE_COMPLETO; },
        updater: function (item) {
            return item.NOMBRE_COMPLETO;

        }
    });

    cargarGrid();

    $("#btnRegInforme").click(function () {

        var url = '/InformeOACI/Index';

        bloquoteObject();

        window.location = url;
    });

    $("#btnBuscar").click(function () {

        if (validDatos()) {
            if (validFecha()) {
                cargarGrid();
            }            
        }
    });

    $('#NOMBRE_COMPLETO').keypress(function (e) {
        if (e.keyCode == 13) {
            if (validDatos()) {
                if (validFecha()) {
                    cargarGrid();
                }
            }
        }
    });
    
    $("#grid").on("click", ".k-grid-Ver", function (e) {
        e.preventDefault();

        var grid = $("#grid").data("kendoGrid");
        var itemData = grid.dataItem(grid.select());
        if (itemData != null) {

            var urlx = '/InformeOACI/Index';

            var url = urlx + '?Index=' + itemData.XID_INFORME_OACI;

            bloquoteObject();

            window.location = url;
        } else {
            bootbox.alert("Seleccione un informe de la tabla");
        }

    });

    $("#grid").on("click", ".k-grid-DescargarInforme", function (e) {
        e.preventDefault();

        var grid = $("#grid").data("kendoGrid");
        var itemData = grid.dataItem($(this).closest("tr"));

        if (itemData != null) {

            var strRuta = "/InformeOACI/DownloadArchivo?"
            strRuta += "Index=" + itemData.ID_ARCHIVO;
            window.open(strRuta);
        }
        //else {
        //    bootbox.alert("Seleccione un registro!");
        //}

    });

    $("#btnHabInforme").click(function (e) {
        e.preventDefault();

        var grid = $("#grid").data("kendoGrid");
        var itemData = grid.dataItem(grid.select());

        if (itemData != null) {

            bootbox.confirm("<b>Desea habilitar el informe correspondiente al mes de " + itemData.DESC_MES + "-" + itemData.DESC_ANIO + ".</b>", function (res) {
                if (res) {

                    $.ajax({
                        datatype: 'json',
                        contentType: "application/json",
                        url: '/InformeOACI/HabilitarInforme',
                        type: 'POST',
                        data: JSON.stringify({ Index: itemData.XID_INFORME_OACI }),
                        beforeSend: function () {

                        },
                        success: function (data) {
                            console.log(data);
                            if (!data.rpta) {
                                errorAddModelo("divError", "ulListaError", data.errores);
                            } else {
                                
                                $('#grid').data('kendoGrid').dataSource.read();
                                $("#grid").data("kendoGrid").refresh();
                            }
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        console.log("Request Failed: " + err);
                    });
                }
            });
            
        }
        else {
            bootbox.alert("Seleccione un informe!");
        }

        
    });

    $("#btnHabInformeUser").click(function (e) {
        e.preventDefault();

        var grid = $("#grid").data("kendoGrid");
        var itemData = grid.dataItem(grid.select());

        var d = new Date();
        var anio = (d.getFullYear()).toString();
        var month = (d.getMonth() + 1).toString();
       
        if (itemData != null) {
            
            var anioactual = parseInt(anio + month);
            var anioselect = parseInt(itemData.DESC_ANIO + itemData.ID_MES);
           
            if (anioactual <= anioselect) {

                bootbox.confirm("<b>Desea habilitar el informe correspondiente al mes de " + itemData.DESC_MES + "-" + itemData.DESC_ANIO + " para su modificación.</b>", function (res) {
                    if (res) {

                        $.ajax({
                            datatype: 'json',
                            contentType: "application/json",
                            url: '/InformeOACI/HabilitarInforme',
                            type: 'POST',
                            data: JSON.stringify({ Index: itemData.XID_INFORME_OACI }),
                            beforeSend: function () {

                            },
                            success: function (data) {
                                console.log(data);
                                if (!data.rpta) {
                                    errorAddModelo("divError", "ulListaError", data.errores);
                                } else {

                                    $('#grid').data('kendoGrid').dataSource.read();
                                    $("#grid").data("kendoGrid").refresh();
                                }
                            }
                        }).fail(function (jqxhr, textStatus, error) {
                            var err = textStatus + ', ' + error;
                            console.log("Request Failed: " + err);
                        });
                    }
                });
                
            }else{
                bootbox.alert("<b>No puede realizar esta acción. El informe no corresponde de este mes.</b>");
            }
            

        }
        else {
            bootbox.alert("Seleccione un informe!");
        }


    });

    $("#btnReporte").on("click", function (e) {
        
        if (validDatos()) {
            if (validFecha()) {
                if (validAnios()) {
                    var Nombre_Completo = $('#NOMBRE_COMPLETO').val();
                    var Id_Direccion = $.trim($("#ID_DIRECCION_MTC_RRHH").data("kendoComboBox").value());
                    var Id_CT = $.trim($("#ID_COORDINACION_TECNICA_RRHH").data("kendoComboBox").value());
                    var str_fec_ini = $('#txtFechaIni').val();
                    var str_fec_fin = $('#txtFechaFin').val();

                    var strRuta = "/InformeOACI/RptInformeOaciAdmin?"
                    strRuta += "NOMBRE_COMPLETO=" + Nombre_Completo;
                    strRuta += "&Id_Direccion=" + Id_Direccion;
                    strRuta += "&Id_CT=" + Id_CT;
                    strRuta += "&str_fec_ini=" + str_fec_ini;
                    strRuta += "&str_fec_fin=" + str_fec_fin;

                    window.open(strRuta);
                }
                
            }
        }

        

    });

});

function cargarGrid() {

    $("#grid").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/InformeOACI/ListaInforme",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
                    Nombre_Completo: $('#NOMBRE_COMPLETO').val(),
                    str_fec_ini: $('#txtFechaIni').val(),
                    str_fec_fin: $('#txtFechaFin').val(),
                    page: options.page,
                    pageSize: options.pageSize,
                    Id_Direccion: $.trim($("#ID_DIRECCION_MTC_RRHH").data("kendoComboBox").value()),
                    Id_CT: $.trim($("#ID_COORDINACION_TECNICA_RRHH").data("kendoComboBox").value())
        
                });
            }
        },
        schema: {
            data: "l_Lista",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_INFORME_OACI: { type: "string" },
                    DESC_ANIO: { type: "string" },
                    DESC_MES: { type: "string" },
                    NOMBRES: { type: "string" },
                    DESC_DIRECCION_MTC: { type: "string" },
                    DESC_COORDINACION: { type: "string" },
                    ID_SEGUIMIENTO_OACI: { type: "string" },
                    ID_ARCHIVO: { type: "string" },
                    ID_MES: { type: "string" }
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
                field: "XID_INFORME_OACI",
                title: "XID_INFORME_OACI",
                hidden: true
            },{
                field: "ARCHIVO_FOTO", width: "70px", title: "FOTO",
                template: '<div align="center"><img class="customer-photo" src="data:image/png;base64,#:ARCHIVO_FOTO#" width="50px;"  /></div>'
            }, {
                field: "NOMBRES",
                title: "NOMBRES",
                flex: 1
            }, {
                field: "DESC_ANIO",
                title: "AÑO",
                width: 60
            }, {
                field: "DESC_MES",
                title: "MES",
                width: 100
            }, {
                field: "DESC_DIRECCION_MTC",
                title: "DIRECCIÓN MTC",
                flex: 1
            }, {
                field: "DESC_COORDINACION",
                title: "COORDINACIÓN TÉCNICA",
                flex: 1
            }, {
                field: "ID_SEGUIMIENTO_OACI",
                title: "ID_SEGUIMIENTO_OACI",
                hidden: true
            }, {
                field: "ID_ARCHIVO",
                title: "ID_ARCHIVO",
                hidden: true
            }, {
                title: "<div align=center>ACCIONES</div>",
                template: " <div align=center> " +
                            "<a href='/InformeOACI/Index?Index= #:XID_INFORME_OACI#' class='btn btn-primary btn-sm k-grid-Editar' data-toggle='tooltip' data-placement='bottom' title='Visualizar Informe'><span class='fa fa-search fa-2x'></span> </a> " +
                            "# if (ID_ARCHIVO != 0) {# <a class='btn btn-default btn-sm k-grid-DescargarInforme' data-toggle='tooltip' data-placement='bottom' title='Descargar Archivo' data-original-title='Descargar Archivo' ><span class='fa fa-file-pdf-o fa-2x'></span></a>#}  #" +
                            "</div>",
                width: 100
            }],
        dataBound: function (e) {
            // get the index of the UnitsInStock cell
            var columns = e.sender.columns;
            var columnIndex = this.wrapper.find(".k-grid-header [data-field=" + "ID_ESTADO_PROGRAMACION" + "]").index();
            //console.log(columns);
            //console.log(columnIndex);

            // iterate the table rows and apply custom row and cell styling
            var rows = e.sender.tbody.children();
            for (var j = 0; j < rows.length; j++) {
                var row = $(rows[j]);
                var dataItem = e.sender.dataItem(row);

                var estado = dataItem.get("ID_SEGUIMIENTO_OACI");
                //var discontinued = dataItem.get("Discontinued");

                if (estado == 1) {
                    row.addClass("porenviar");
                } else if (estado == 2) {
                    row.addClass("enviado");
                } 

            }

        }
    }).data("kendoGrid");

}

function validDatos() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#txtFechaIni").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#txtFechaIni").parents("span").addClass("valError");
        objData.push({ "txtFechaIni": [{ ErrorMessage: "Debe ingresar una fecha inicio válida" }] })
    }
    if ($("#txtFechaFin").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#txtFechaFin").parents("span").addClass("valError");
        objData.push({ "txtFechaFin": [{ ErrorMessage: "Debe ingresar una fecha fin válida" }] })
    }

    if (flg) {
        $("#divError").hide();
    }
    else {
        $("#divError").html('<strong>No se puede buscar</strong><ul id="ulListaError"></ul>');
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
        $("#divError").html('<strong>No se puede buscar</strong><ul id="ulListaError"></ul>');
        errorAddJS("divError", "ulListaError", objData)
    }

    return flg;
}

function validAnios() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    var anoInicio = $("#txtFechaIni").data("kendoDatePicker").value().getFullYear();
    var anoFin = $("#txtFechaFin").data("kendoDatePicker").value().getFullYear();

    
    if (anoInicio != anoFin) {
        flg = false;
        $("#txtFechaIni").parents("span").addClass("valError");
        $("#txtFechaFin").parents("span").addClass("valError");
        objData.push({ "txtFechaFin": [{ ErrorMessage: "Para descargar el reporte debe seleccionar el mismo año" }] })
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