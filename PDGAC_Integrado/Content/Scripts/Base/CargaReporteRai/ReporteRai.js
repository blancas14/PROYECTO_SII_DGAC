function cargarGridReporteRaiDestinatario() {

    $("#GridDestinatarios").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/CargaReportesRai/ListarReportesRaiDestinatario",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ Id_Reporte_Rai: $("#ID_REPORTE_RAI").val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "DATA",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    ID_REPORTE_RAI_DESTI: { type: "string" },
                    ID_REPORTE_RAI: { type: "string" },
                    DESTINATARIO: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }


                }
            }
        },
        pageSize: 5,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#GridDestinatarios").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "multiple",
        //height: 400,
        columns: [
            {
                field: "ID_REPORTE_RAI_DESTI",
                title: "ID_REPORTE_RAI_DESTI",
                hidden: true
            }, {
                field: "ID_REPORTE_RAI",
                title: "ID_REPORTE_RAI",
                hidden: true
            }, {
                field: "DESTINATARIO",
                title: "DESTINATARIO",
                flex: 1
            }]
    }).data("kendoGrid");

}


function cargarGridAsignacionMatricula() {
    $("#gridMatriculas").html('');
    
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/CargaReportesRai/ListarAsignacionMatriculas",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ XId_Reporte_Rai: $("#XID_REPORTE_RAI").val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_GEND_REPORTE_RAI_AERONAVE_PA",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    RNUM: { type: "string" },
                    XID_REPORTE_RAI: { type: "string" },
                    XID_AERONAVE_PA: { type: "string" },
                    XCONTREGISTRO: { type: "string" },
                    XID_PERSONA_JURIDICA: { type: "string" },
                    MATRICULA: { type: "string" },
                    RAZON_SOCIAL: { type: "string" }
                }
            }
        },
        pageSize: 5,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridMatriculas").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "multiple",
        //height: 300,
        columns: [
             {
                 field: "RNUM",
                 title: "<div style='text-align:center;'><strong>N°</strong></div>",
                 width: 70,
                 template: '<div style="text-align:center;">#= RNUM #</div>'
             }, {
                 field: "XID_RAI_AERONAVE_PA",
                title: "XID_RAI_AERONAVE_PA",
                hidden: true
             }, {
                 field: "XID_REPORTE_RAI",
                 title: "XID_REPORTE_RAI",
                 hidden: true
             }, {
                 field: "XID_AERONAVE_PA",
                 title: "XID_AERONAVE_PA",
                 hidden: true
             }, {
                 field: "XID_PERSONA_JURIDICA",
                 title: "XID_PERSONA_JURIDICA",
                 hidden: true
             }, {
                field: "MATRICULA",
                title: "<div style='text-align:center;'><strong>MATRÍCULA</strong></div>",
                width: 150,
                template: '<div style="text-align:center;">#= MATRICULA #</div>'
             }, {
                 field: "RAZON_SOCIAL",
                 title: "<div style='text-align:center;'><strong>ACTUAL RESPONSABLE</strong></div>",
                 width: 350
             }, {
                 title: "<div align=center><strong>ACCIONES</strong></div>",
                 template: "<div align=center> " +
                           "<a class='btn btn-primary btn-xs k-grid-RptQuitarAsignacion' data-toggle='tooltip' data-placement='bottom' title='Quitar Asignacion'><span class='glyphicon glyphicon-remove'></span></a> " +
                           "<a class='btn btn-primary btn-xs k-grid-VerInspectores' data-toggle='tooltip' data-placement='bottom' title='Ver Inspectores Responsales'><span class='glyphicon glyphicon-user'></span></a> " +
                           "</div>" ,
                 width: 250
             }]
    }).data("kendoGrid");


}



function validaReporteConsulta() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#txt_Matricula").val().trim() == "") {
        flg = false;
        objData.push({ "txt_Matricula": [{ ErrorMessage: "Debe ingresar una Matricula" }] })
    }

    if (flg) {
        $("#divErrorConsulta").hide();
    }
    else {
        $("#divErrorConsulta").html('<strong>No se puede grabar</strong><ul id="ulListaErrorConsulta"></ul>');
        errorAddJS("divErrorConsulta", "ulListaErrorConsulta", objData)
    }

    return flg;
}

function fn_MostrarConsultaAeronave()
{
    if (validaReporteConsulta()) {

        var Str_Matricula = $("#txt_Matricula").val();

        $.ajax({
            datatype: 'json',
            url: '/CargaReportesRai/MostrarReporte',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                 Str_Matricula: Str_Matricula
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                //console.log(data);
                $("#div_Informacion").html(data.resultado);

                desbloqObject();
            }

        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });

    }
}


function ConsultaAeronave(obj) {

    var url = '/CargaReportesRai/DatosMatricula';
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
        url: url + '?xmatricula=' + obj,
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

function ConsultaEmpresa(obj) {

    var url = '/CargaReportesRai/DatosEmpresa';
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
        url: url + '?xpersona_juridica=' + obj,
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

function AsignarAeronave(obj) {

    var array = obj.split('/');

   

    bootbox.confirm("¿Desea Asignar a la categorización la matricula : <strong>" + array[0] + "</strong> ?", function (result) {
        if (result) {

            
            console.log(obj);
            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/CargaReportesRai/SaveMatricula',
                type: 'POST',
                data: JSON.stringify({
                    XID_REPORTE_RAI: $("#XID_REPORTE_RAI").val(),
                    objMatricula: array[0],
                    XID_AERONAVE_PA: array[1],
                    XCONTREGISTRO: array[2],
                    XID_PERSONA_JURIDICA: array[3]
                }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {

                    console.log(data);
                    if (!data.rpta) {
                        errorAddModelo("divErrorConsulta", "ulListaErrorConsulta", data.errores);
                    } else {

                        cargarGridAsignacionMatricula();
                        $("#div_Informacion").html("");
                        bootbox.alert(data.errores);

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

}



function validaInformacion()
{
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($('#chbxSinEmpresa').is(':checked')) {
        if ($("#XPERSONAJURIDICA").val().trim() == "") {
            flg = false;
            objData.push({ "txt_Razon_Social": [{ ErrorMessage: "Debe Seleccionar una Empresa" }] })
        }
    }
    else {
        if ($("#XMATRICULA").val().trim() == "") {
            flg = false;
            objData.push({ "txt_Matricula": [{ ErrorMessage: "Debe Seleccionar una Matricula" }] })
        }
    }

    var listInspectores = [];
    $('input[name*="chkInspector"]').each(function () {
        if ($(this).is(':checked')) {
            listInspectores.push($(this).val());
        }
    });

    if (listInspectores.length == 0)
    {
            flg = false;
            objData.push({ "chkInspector": [{ ErrorMessage: "Debe Seleccionar almenos  Un Inspector" }] })   
    }

    if ($("#XID_AREA_RESTRICTIVA_RAI").data("kendoComboBox").value() == null || $("#XID_AREA_RESTRICTIVA_RAI").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_AREA_RESTRICTIVA_RAI_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_AREA_RESTRICTIVA_RAI": [{ ErrorMessage: "Debe seleccionar un area Restrictiva" }] })
    }

    if ($("#XID_PRECATEGORIZACION_RAI").data("kendoComboBox").value() == null || $("#XID_PRECATEGORIZACION_RAI").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_PRECATEGORIZACION_RAI_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_PRECATEGORIZACION_RAI": [{ ErrorMessage: "Debe seleccionar una precategorizacion" }] })
    }

    if ($("#XID_TIPO_OCURRENCIA_RAI").data("kendoComboBox").value() == null || $("#XID_TIPO_OCURRENCIA_RAI").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_OCURRENCIA_RAI_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_OCURRENCIA_RAI": [{ ErrorMessage: "Debe Seleccionar un tipo de Ocurrencia" }] })
    }

    if ($("#XID_FASE_VUELO_RAI").data("kendoComboBox").value() == null || $("#XID_FASE_VUELO_RAI").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_FASE_VUELO_RAI_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_FASE_VUELO_RAI": [{ ErrorMessage: "Debe seleccionar la fase de Vuelo" }] })
    }

    if ($("#OBSERVACION").val().trim() == "") {
        flg = false;
        objData.push({ "OBSERVACION": [{ ErrorMessage: "Debe Ingresar una Observacion" }] })
    }

    if (flg) {
        $("#divErrorTab2").hide();
    }
    else {
        $("#divErrorTab2").html('<strong>No se puede Continuar</strong><ul id="ulListaErrorTab2"></ul>');
        errorAddJS("divErrorTab2", "ulListaErrorTab2", objData)
    }

    return flg;
}



$(document).on("click", "a.offsite", function () {
    $('#rpt2').find('input[name*="chkInspector"]').each(function () {

        if ($("#ChbxInspectorAll").is(':checked')) {
            $(this).prop('checked', true);
        } else {
            $(this).prop('checked', false);
        }
    });
});



$(document).ready(function () {
    cargarGridReporteRaiDestinatario();

    //cargarGridAsignacionMatricula();

    
    $('#txt_Matricula').keypress(function (e) {
        if (e.keyCode == 13) {
            $("#div_Informacion").html("");
            validaReporteConsulta();
        }
    });
   

    //EVENTO KEYPRESSED PARA LA BUSQUEDA DE PERSONAS JURIDICAS
    
    
    $('#txt_Matricula').typeahead({
        source: function (query, process) {

            $("#XMATRICULA").val('');
            
            return $.ajax({
                    datatype: 'json',
                    url: '/CargaReportesRai/ListaMatricula',
                    type: 'GET',
                    contentType: "application/json",
                    data: { filtro: query },
                    beforeSend: function () {
                        $("#span_consulta").show();
                    },
                    success: function (data) {
                        $("#span_consulta").hide();
                        var dato = [];
                        $.each(data.l_Autocomplete, function (index, item) {
                            dato.push({
                                label: item.label,
                                value: item.value
                            });

                        });
                        return process(dato);
                    }
                });
            
        },
        displayText: function (item) { return item.label; },
        afterSelect: function (item) {

            $("#XMATRICULA").val(item.value);

            $("#div_Informacion").html("");

            $.ajax({
                datatype: 'json',
                url: '/CargaReportesRai/MostrarReporte',
                type: 'POST',
                contentType: "application/json",
                data: JSON.stringify({
                    Str_Matricula: item.value
                }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    //console.log(data);
                    $("#div_Informacion").html(data.resultado);

                    desbloqObject();
                }

            }).fail(function (jqxhr, textStatus, error) {
                var err = textStatus + ', ' + error;
                desbloqObject();
            });


        }
    });
    

    //EVENTO KEYPRESSED PARA LA BUSQUEDA DE PERSONAS JURIDICAS
    $('#txt_Razon_Social').typeahead({
        source: function (query, process) {

            $("#XPERSONAJURIDICA").val('');

            return $.getJSON(
                '/PersonaJuridicaCert/ListaPersonaJuridica',
                { filtro: query },
                function (data) {
                    var dato = [];
                    $.each(data.l_Autocomplete, function (index, item) {
                        dato.push({
                            label: item.label,
                            value: item.value
                        });
                    });
                    return process(dato);
                });
        },
        displayText: function (item) { return item.label; },
        afterSelect: function (item) {
            console.log(item.value);

            $("#XPERSONAJURIDICA").val(item.value);
            $("#div_InformacionEmpresa").html("");

            $.ajax({
                datatype: 'json',
                url: '/CargaReportesRai/MostrarReporteEmpresa',
                type: 'POST',
                contentType: "application/json",
                data: JSON.stringify({
                    XPERSONA_JURIDICA: item.value
                }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {

                    $("#div_InformacionEmpresa").html(data.resultado);

                    desbloqObject();
                }

            }).fail(function (jqxhr, textStatus, error) {
                var err = textStatus + ', ' + error;
                desbloqObject();
            });


        }
    });


    $("#XID_AREA_RESTRICTIVA_RAI").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_AREA_RESTRICTIVA_RAI",
        placeholder : "[SELECCIONE]",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#XID_PRECATEGORIZACION_RAI").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_PRECATEGORIZACION_RAI",
        placeholder: "[SELECCIONE]",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#XID_TIPO_OCURRENCIA_RAI").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_TIPO_OCURRENCIA_RAI",
        placeholder: "[SELECCIONE]",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#XID_FASE_VUELO_RAI").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_FASE_VUELO_RAI",
        placeholder: "[SELECCIONE]",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });





    $('a[data-toggle="tab"]').on('click', function () {
        if ($(this).parent('li').hasClass('disabled')) {
            return false;
        };
    });



    $("#btnNextTab1").click(function () {

        $("#tab1").removeClass('active').addClass('disabled');
        $("#tab2").removeClass('disabled').addClass('active');
        $("#rpt1").removeClass('active');
        $("#rpt2").addClass('active');
    });

    $("#btnPrevtTab2").click(function () {

        $("#tab1").removeClass('disabled').addClass('active');
        $("#tab2").removeClass('active').addClass('disabled');
        $("#rpt1").addClass('active');
        $("#rpt2").removeClass('active');

    });


    $("#btnNextTab2").click(function () {

        if (validaInformacion())
        {
            
            $("#tab2").removeClass('active').addClass('disabled');
            $("#tab3").removeClass('disabled').addClass('active');
            $("#rpt2").removeClass('active');
            $("#rpt3").addClass('active');
        }
        
        

    });

    $("#btnPrevTab3").click(function () {

        $("#tab2").removeClass('disabled').addClass('active');
        $("#tab3").removeClass('active').addClass('disabled');
        $("#rpt2").addClass('active');
        $("#rpt3").removeClass('active');

    });

    $("#btnFinalizar").click(function () {

        bootbox.confirm("¿Esta seguro de Finalizar el Proceso ?", function (result) {
            if (result) {


                var T_GEND_REPORTE_RAI_AERONAVE_PA = {
                    
                    ID_RAI_AERONAVE_PA : 0,
                    FLG_OPCION_MATRICULA : $('#chbxSinEmpresa').is(':checked') == true ? false : true,
                    ID_REPORTE_RAI : 0,
                    ID_AERONAVE_PA : 0,
                    CONTREGISTRO : 0,
                    MATRICULA : $("#XMATRICULA").val().trim(),
                    ID_PERSONA_JURIDICA : 0,
                    ID_AREA_RESTRICTIVA_RAI : 0,
                    ID_FASE_VUELO_RAI : 0,
                    ID_PRECATEGORIZACION_RAI : 0,
                    ID_TIPO_OCURRENCIA_RAI : 0,
                    OBSERVACION: $("#OBSERVACION").val().trim(),
                    FLG_ESTADO: true,
                    ID_USUARIO_REG: null,
                    FEC_REG: null,
                    ID_USUARIO_ACT: null,
                    FEC_ACT: null,
                    XID_RAI_AERONAVE_PA : null,
                    XID_REPORTE_RAI: $("#XID_REPORTE_RAI").val().trim(),
                    XID_AERONAVE_PA : null,
                    XID_PERSONA_JURIDICA: $("#XPERSONAJURIDICA").val().trim(),
                    XID_AREA_RESTRICTIVA_RAI: $("#XID_AREA_RESTRICTIVA_RAI").val().trim(),
                    XID_FASE_VUELO_RAI: $("#XID_FASE_VUELO_RAI").val().trim(),
                    XID_PRECATEGORIZACION_RAI: $("#XID_PRECATEGORIZACION_RAI").val().trim(),
                    XID_TIPO_OCURRENCIA_RAI: $("#XID_TIPO_OCURRENCIA_RAI").val().trim()
                }



                console.log(T_GEND_REPORTE_RAI_AERONAVE_PA);

                var L_T_GEND_REPORTE_INSPECTOR_RAI = [];
                $('input[name*="chkInspector"]').each(function () {
                    if ($(this).is(':checked')) {

                        var _Inspector = $(this).val();
                        var array_Inspector = _Inspector.split('|');

                        var T_GEND_REPORTE_INSPECTOR_RAI = {
                            ID_REPORTE_INSPECTOR_RAI: 0,
                            XID_RAI_AERONAVE_PA: null,
                            ID_GIRO: array_Inspector[0],
                            ID_HABILITACION: array_Inspector[1],
                            ID_PERSONA_JURIDICA: array_Inspector[2],
                            XID_INSPECTOR: array_Inspector[3],
                            XID_TIPO_INSPECTOR: array_Inspector[4],
                            FLG_ESTADO:  true ,
                            ID_USUARIO_REG: null,
                            FEC_REG: null,
                            ID_USUARIO_ACT: null,
                            FEC_ACT: null
                        }

                        L_T_GEND_REPORTE_INSPECTOR_RAI.push(T_GEND_REPORTE_INSPECTOR_RAI);
                    }
                });

                console.log(L_T_GEND_REPORTE_INSPECTOR_RAI);

                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/CargaReportesRai/SaveNotificacion',
                    type: 'POST',
                    data: JSON.stringify({
                        objReporteRai: T_GEND_REPORTE_RAI_AERONAVE_PA,
                        lReporteInspector: L_T_GEND_REPORTE_INSPECTOR_RAI
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        console.log(data);
                        if (!data.rpta) {
                            errorAddModelo("divErrorTab3", "ulListaErrorTab3", data.errores);
                        } else {

                            $(location).attr("href", '/CargaReportesRai/Index');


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



    $('#chbxSinEmpresa').click(function () {

        $(".valError").removeClass("valError");
        $("#divErrorTab2").hide();

        if ($('#chbxSinEmpresa').is(':checked')) {

            $("#txt_Razon_Social").val('');
            $("#txt_Matricula").val('');
            $("#txt_Matricula").addClass('disabled');
            $("#BusMatricula").hide();
            $("#div_Informacion").html("");
            $("#ConsultaDatosMatricula").hide();
            $("#ConsultaDatosEmpresa").show();
            $("#txt_Razon_Social").focus();

        }
        else {
            $("#txt_Matricula").val('');
            $("#txt_Matricula").removeClass('disabled');
            $("#BusMatricula").show();
            $("#txt_Matricula").focus();
            $("#div_InformacionEmpresa").html("");
            $("#ConsultaDatosMatricula").show();
            $("#ConsultaDatosEmpresa").hide();
        }
    });


    var maxLength = 300;
    $('#OBSERVACION').keyup(function () {
        var length = $(this).val().length;
        var length = maxLength - length;
        $('#chars').text(length + ' caracteres restantes');
    });

    $('[data-toggle="tooltip"]').tooltip();

});