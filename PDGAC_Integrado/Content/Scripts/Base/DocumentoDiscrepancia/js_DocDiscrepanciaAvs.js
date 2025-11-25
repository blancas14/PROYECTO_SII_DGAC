$(document).ready(function () {


    $("#FEC_DOCUMENTO").kendoDatePicker();
    $("#FEC_EXTENSION").kendoDatePicker();



    $("#XID_TIPO_DOCU_DISCREPANCIA").toggleDisable();
    //Levantamiento();
    var XTIPDOCUDISCREPANCIA = $("#XTIPDOCUDISCREPANCIA").val();


    $("#XID_TIPO_DOCUMENTO_DS").kendoComboBox({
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


    $("#XID_TIPO_DOCU_DISCREPANCIA").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {


            //alert(this.value());
            var cmb = this;

            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }


        },
    });

    cargarDocumentoDiscrepancia();

    if (XTIPDOCUDISCREPANCIA == $("#XID_TIPO_DOCU_DISCREPANCIA  option:selected").val()) {
        Levantamiento();
    }
    else {
        Extension();
    }

    

});

function Levantamiento() {
    $("#divTipoDoc").show();
    $("#divNro").show();
    $("#divDescrip").hide();
    $("#divFechaDoc").show();
    $("#divFechaExten").hide();

    $("#lblTipoDoc").addClass("asterisco");
    $("#lblFechaDoc").addClass("asterisco");

    $("#XNRO_DOC").val("");
    $("#DESCRIPCION").val("");
    $("#FEC_DOCUMENTO").data("kendoDatePicker").value("");
    $("#FEC_EXTENSION").data("kendoDatePicker").value("");

    $("#btnModifyDocumentoDiscrepancia").hide();

}
function Extension() {
    $("#divTipoDoc").hide();
    $("#divNro").show();
    $("#divDescrip").show();
    $("#divFechaDoc").show();
    $("#divFechaExten").show();

    //$("#lblNro").addClass("asterisco");
    $("#lblFechaExtension").addClass("asterisco");
    $("#lblFechaDoc").addClass("asterisco");

    $("#XID_TIPO_DOCUMENTO_DS").data("kendoComboBox").value("");
    //$("#XNRO_DOC").val("");
    //$("#DESCRIPCION").val("");
    $("#FEC_DOCUMENTO").data("kendoDatePicker").value("");
    $("#FEC_EXTENSION").data("kendoDatePicker").value("");
    $("#XNRO_DOC").toggleDisable();
    $("#btnModifyDocumentoDiscrepancia").hide();
}

function cargarDocumentoDiscrepancia() {

    $("#gridDocumentoDiscrepancia").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/DocumentoDiscrepancia/ListarDiscrepanciaAvsec",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objOficioInspeccion: $("#XID_OFICIO_INSP").val(), objTipoInspeccion: $("#CT_GENM_ACTIVIDAD_DS_XID_TIPO_INSPECCION").val(), objTipoDocuDiscrep: $('#XOPCIONES').val() });
            }
        },
        schema: {
            data: "l_Discrepancias_Avsec",
            total: "pageSize",
            type: 'json',
            model: {
                id: "XDISCREPANCIA",
                fields: {
                    XDISCREPANCIA: { editable: false, nullable: true }

                }
            }
        }//,
        /*
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
        */
    });

    var grid = $("#gridDocumentoDiscrepancia").kendoGrid({
        resizable: true,
        scrollable: true,
        height: "150px",
        dataSource: dataSource,
        scrollable: true,
        pageable: false, 
        columns: [
            {
                title: "<input type='checkbox' class='selectAllavsec' />",
                width: 10,
                //template: "<input type='checkbox' class='checkbox' />"
                template: "#if (XVALIDA_LEVANTAMIENTO == 0 ) {# <input type='checkbox' class='checkboxavsec' /> #} # ",
            }, {
                field: "XDISCREPANCIA",
                title: "ID_DISCREPANCIA",
                hidden: true
            }, {
                field: "XESTADO_DISCREPANCIA_DS",
                title: "ID_ESTADO_DISCREPANCIA_DS",
                hidden: true
            }, {
                field: "XDISCREP_CRI_COORDI_DS",
                title: "XDISCREP_CRI_COORDI_DS",
                hidden: true
            }, {
                field: "DOCUMENTO_SUSTENTO",
                title: "DOCUMENTO_SUSTENTO",
                hidden: true
            }, {
                field: "ORDEN",
                width: 20,
                title: "Nº"
            }, {
                field: "OBSERVACION_RESUMEN",
                width: 200,
                title: "DISCREPANCIA",
                attributes: {
                    style: "text-align: justify; font-size: 10px"
                }
            }, {
                field: "DESCRIPCION_ESTADO_DISC",
                width: 30,
                title: "ESTADO",
                attributes: {
                    style: "text-align: justify; font-size: 10px"
                }
            }, {
                field: "XFECHA_VENCIMIENTO",
                title: "VENCE",
                width: 30,
                attributes: {
                    style: "text-align: justify; font-size: 10px"
                }
            }, {
                field: "DESCRIPCION_CRIPTICIDAD",
                width: 40,
                title: "CRITICIDAD"
            }, {
                field: "XVALIDA_LEVANTAMIENTO",
                hidden: true
            }, {
                field: "XVALIDA_VENCIMIENTO",
                hidden: true
            }, {
                field: "XVALIDA_ESTADO",
                hidden: true
            }, {
                field: "XVALIDA_DISCREPANCIA",
                hidden: true
            }/*, {
                template: "#if (XVALIDA_DISCREPANCIA == 0 && XVALIDA_ESTADO == 0) {# <a class='k-button k-button-icontext k-grid-cancel' ><span class='k-icon k-cancel'></span>Eliminar</a> #} # ",
                width: 50
            }*/
        ]
    }).data("kendoGrid");

    grid.table.on("change", ".checkboxavsec", selectRowAvsec);

    $(".selectAllavsec").click(function () {
        //ConsultaDiscrepancia()
       // $('#gridDocumentoDiscrepancia').data('kendoGrid').dataSource.read();
       // $("#gridDocumentoDiscrepancia").data("kendoGrid").refresh();
        var checkbox = $(this);
        checkAllCheckAvsec(checkbox);

    });

}

var checkedAvsecIds = {};

//on click of the checkbox:
function selectRowAvsec() {
    var checked = this.checked,
    row = $(this).closest("tr"),
    grid = $("#gridDocumentoDiscrepancia").data("kendoGrid"),
    dataItem = grid.dataItem(row);


    if (checked) {
        //-select the row
        row.addClass("k-state-selected");
        checkedAvsecIds[dataItem.id] = {
            "XDISCREPANCIA": dataItem.XDISCREPANCIA,
            "XESTADO_DISCREPANCIA_DS": dataItem.XESTADO_DISCREPANCIA_DS,
            "XDISCREP_CRI_COORDI_DS": dataItem.XDISCREP_CRI_COORDI_DS,
            "DESCRIPCION_ESTADO_DISC": dataItem.DESCRIPCION_ESTADO_DISC,
            "ORDEN": dataItem.ORDEN,
            "XFECHA_VENCIMIENTO": dataItem.XFECHA_VENCIMIENTO,
            "DESCRIPCION_CRIPTICIDAD": dataItem.DESCRIPCION_CRIPTICIDAD,
            "DOCUMENTO_SUSTENTO": dataItem.DOCUMENTO_SUSTENTO,
            "OBSERVACION_DISC": dataItem.OBSERVACION_DISC,
            "XVALIDA_LEVANTAMIENTO": dataItem.XVALIDA_LEVANTAMIENTO,
            "XVALIDA_VENCIMIENTO": dataItem.XVALIDA_VENCIMIENTO
        };

        console.log(checkedAvsecIds);
    } else {
        //-remove selection
        delete checkedAvsecIds[dataItem.id];
        row.removeClass("k-state-selected");
        console.log(checkedAvsecIds);
    }
}

function checkAllCheckAvsec(ele) {
    console.log(ele);
    var grid = $('#gridDocumentoDiscrepancia').data('kendoGrid');
    grid.refresh();   
    
    grid.table.find("tr")
                .find("td:first input")
                .attr("checked", ele.is(":checked"))
                .trigger("change")
    ;
        
}

function validDatosDocumentoDiscrepancia() {
    var TIPDOCDISCREPANCIA = $("#XTIPDOCUDISCREPANCIA").val();
    //alert(TIPDOCDISCREPANCIA);
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;


    if ($("#XID_TIPO_DOCU_DISCREPANCIA").data("kendoComboBox").value() == TIPDOCDISCREPANCIA) {

        if ($("#XID_TIPO_DOCUMENTO_DS").data("kendoComboBox").value() == null || $("#XID_TIPO_DOCUMENTO_DS").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="XID_TIPO_DOCUMENTO_DS_listbox"]').parents("span").addClass("valError");
            objData.push({ "XID_TIPO_DOCUMENTO_DS": [{ ErrorMessage: "Debe seleccionar el tipo documento" }] })
        }
        if ($("#FEC_DOCUMENTO").data("kendoDatePicker").value() == null) {
            flg = false;
            $("#FEC_DOCUMENTO").parents("span").addClass("valError");
            objData.push({ "FEC_DOCUMENTO": [{ ErrorMessage: "Debe ingresar una fecha valida para la fecha del documento" }] })
        }
        if (flg) {
            $("#divErrorDocumentoDiscrepancia").hide();
        }
        else {
            $("#divErrorDocumentoDiscrepancia").html('<strong>No se puede grabar</strong><ul id="ulListaDocumentoDiscrepancia"></ul>');
            errorAddJS("divErrorDocumentoDiscrepancia", "ulListaDocumentoDiscrepancia", objData)
        }

    } else {
        /*if ($("#XNRO_DOC").val().trim() == "") {
            flg = false;
            objData.push({ "XNRO_DOC": [{ ErrorMessage: "Debe ingresar el número" }] })
        }*/
        if ($("#FEC_DOCUMENTO").data("kendoDatePicker").value() == null) {
            flg = false;
            $("#FEC_DOCUMENTO").parents("span").addClass("valError");
            objData.push({ "FEC_DOCUMENTO": [{ ErrorMessage: "Debe ingresar una fecha valida para la fecha del documento" }] })
        }
        if ($("#FEC_EXTENSION").data("kendoDatePicker").value() == null) {
            flg = false;
            $("#FEC_EXTENSION").parents("span").addClass("valError");
            objData.push({ "FEC_EXTENSION": [{ ErrorMessage: "Debe ingresar una fecha valida para la fecha de extensión" }] })
        }
        if (flg) {
            $("#divErrorDocumentoDiscrepancia").hide();
        }
        else {
            $("#divErrorDocumentoDiscrepancia").html('<strong>No se puede grabar</strong><ul id="ulListaDocumentoDiscrepancia"></ul>');
            errorAddJS("divErrorDocumentoDiscrepancia", "ulListaDocumentoDiscrepancia", objData)
        }
    }





    return flg;
}

$("#btnRegistroDocumentoDiscrepancia").click(function () {
    $("#FLG_GENERAOFICIO_REITERATIVO").val('0');
    var TIPDOCDISCREPANCIA = $("#XTIPDOCUDISCREPANCIA").val();

    if (validDatosDocumentoDiscrepancia()) {

        var LisAntDiscrepancia = [];

        $.each(checkedIds, function (index, item) {

            var o_T_Genm_DocumentoDiscrepancia = {
                XID_DISCREPANCIA: item.XDISCREPANCIA
            }

            LisAntDiscrepancia.push(o_T_Genm_DocumentoDiscrepancia);
        });

        $.each(checkedAvsecIds, function (index, item) {

            var o_T_Genm_DocDiscrepanciaAvsec = {
                XID_DISCREPANCIA: item.XDISCREPANCIA
            }

            LisAntDiscrepancia.push(o_T_Genm_DocDiscrepanciaAvsec);
        });
        console.log(LisAntDiscrepancia);

        
        var T_GENM_DOCUMENTO_DISCREPANCIA = {
            ID_DOCUMENTO_DISCREPANCIA: 0,
            //NRO_DOC: $("#NRO_DOC").val().trim(),
            XNRO_DOC: $("#XNRO_DOC").val().trim(),
            DESCRIPCION: $("#DESCRIPCION").val().trim(),
            FEC_DOCUMENTO: $("#FEC_DOCUMENTO").val(),
            XFEC_EXTENSION: $("#FEC_EXTENSION").val(),
            FLG_ESTADO: null,
            ID_USUARIO_REG: null,
            FEC_REG: null,
            ID_USUARIO_ACT: null,
            FEC_ACT: null,
            XID_DOCUMENTO_DISCREPANCIA: $("#XID_DOCUMENTO_DISCREPANCIA").val().trim(),
            XID_TIPO_DOCU_DISCREPANCIA: $("#XID_TIPO_DOCU_DISCREPANCIA").data("kendoComboBox").value(),
            XID_TIPO_DOCUMENTO_DS: $("#XID_TIPO_DOCUMENTO_DS").data("kendoComboBox").value(),
            XINSPECCION_BASE: $("#XINSPECCION_BASE").val().trim()            
            
        }

        console.log(T_GENM_DOCUMENTO_DISCREPANCIA);
        
        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/DocumentoDiscrepancia/SaveDocumentoDiscrepancia',
            type: 'POST',
            async: false,
            data: JSON.stringify({ objDocumentoDiscrepancia: LisAntDiscrepancia, objTGenmDocumentoDiscrepancia: T_GENM_DOCUMENTO_DISCREPANCIA }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorDocumentoDiscrepancia", "ulListaDocumentoDiscrepancia", data.errores);
                    desbloqObject();
                } else {

                                       
                    $("#btnVerDocumentos").show();
                    ConsultaDiscrepancia();
                    cargarDocumentoDiscrepancia();
                    AgregarDocumento();
                    $(".buscarInspeccion").click();
                    
                    if ($("#XCOORDINACIONTECNICA").val() == 61) {                        
                        cargarGridInspeccionBase();
                    }

                    console.log('reitsca');
                    console.log('reita');
                    $("#FLG_GENERAOFICIO_REITERATIVO").val('1');
                   
                    //$("#contenedor2").modal('hide');
                }

                desbloqObject();
                
                

            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
            desbloqObject();
        });
        console.log($("#FLG_GENERAOFICIO_REITERATIVO").val());
        console.log('11111111111')
        if ($("#FLG_GENERAOFICIO_REITERATIVO").val() == '1')
        {
           // $("#contenedor2").modal('hide');

            if ($("#XID_TIPO_DOCU_DISCREPANCIA").data("kendoComboBox").value() != TIPDOCDISCREPANCIA) {                

               // $("#btnReiterativo").click();
                console.log($("#XINSPECCION").val());
                var url = "/Reiterativo/Reiterativo";
                modalAjaxRequestGet3(url, "", "", "XINPECCION=" + $("#XINSPECCION").val());


            }
        }
        
    }
});

function AgregarDocumento() {
    $("#FEC_DOCUMENTO").data("kendoDatePicker").value("");
    $("#FEC_DOCUMENTO").val('');

    $("#FEC_EXTENSION").data("kendoDatePicker").value("");
    $("#FEC_EXTENSION").val('');

    $("#XNRO_DOC").val('');
    $("#DESCRIPCION").val('');

    $("#XID_TIPO_DOCUMENTO_DS").data("kendoComboBox").value("");
    $("#btnRegistroDocumentoDiscrepancia").prop('disabled', true);
    //$("#btnRegistroDocumentoDiscrepancia").hide();
}

function onChange(arg) {
    var entityGrid = $("#gridDocumentoDiscrepancia").data("kendoGrid");
    var selectedItem = entityGrid.dataItem(entityGrid.select());

    if ($("#XTIPDOCUDISCREPANCIA").val() != $("#XID_TIPO_DOCU_DISCREPANCIA").data("kendoComboBox").value()) {
        DataDocumentoDiscrepancia(selectedItem.XID_DOCUMENTO_DISCREPANCIA);
    }
}

function DataDocumentoDiscrepancia(obj) {
    $.ajax({
        datatype: 'json',
        url: '/DocumentoDiscrepancia/CargarDocumentoDiscrepancia',
        contentType: "application/json",
        type: 'POST',
        data: JSON.stringify({ ObjIdDocumentoDiscrepancia: obj }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            var l_CargarDocumentoDiscrepancia = data.l_CargarDocumentoDiscrepancia
            console.log(l_CargarDocumentoDiscrepancia[0]);
            $("#XNRO_DOC").val(l_CargarDocumentoDiscrepancia[0].XNRO_DOC);
            $("#DESCRIPCION").val(l_CargarDocumentoDiscrepancia[0].DESCRIPCION);
            $("#FEC_EXTENSION").data("kendoDatePicker").value(l_CargarDocumentoDiscrepancia[0].FEC_EXTENSION);
            $("#FEC_DOCUMENTO").data("kendoDatePicker").value(l_CargarDocumentoDiscrepancia[0].FEC_DOCUMENTO);

            $("#XID_TIPO_DOCUMENTO_DS").data("kendoComboBox").value(l_CargarDocumentoDiscrepancia[0].XID_DOCUMENTO_DISCREPANCIA);
            $("#XID_TIPO_DOCUMENTO_DS").data("kendoComboBox").text(l_CargarDocumentoDiscrepancia[0].DES_TIP_DOCU_DS);

            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        desbloqObject();
    });
}

$("#btnModifyDocumentoDiscrepancia").click(function () {


    var dataDocumentoDiscrepancia = $("#gridDocumentoDiscrepancia").data("kendoGrid");
    var itemDataDocumentoDiscrepancia = dataDocumentoDiscrepancia.dataItem(dataDocumentoDiscrepancia.select());
    if (itemDataDocumentoDiscrepancia != undefined) {

        if (validDatosDocumentoDiscrepancia()) {

            var T_GENM_DOCUMENTO_DISCREPANCIA = {
                ID_DOCUMENTO_DISCREPANCIA: 0,
                XNRO_DOC: $("#XNRO_DOC").val().trim(),
                DESCRIPCION: $("#DESCRIPCION").val().trim(),
                FEC_DOCUMENTO: $("#FEC_DOCUMENTO").val(),
                XFEC_EXTENSION: $("#FEC_EXTENSION").val(),
                FLG_ESTADO: null,
                ID_USUARIO_REG: null,
                FEC_REG: null,
                ID_USUARIO_ACT: null,
                FEC_ACT: null,
                XID_DOCUMENTO_DISCREPANCIA: itemDataDocumentoDiscrepancia.XID_DOCUMENTO_DISCREPANCIA,
                XID_TIPO_DOCU_DISCREPANCIA: $("#XID_TIPO_DOCU_DISCREPANCIA").data("kendoComboBox").value(),
                XID_TIPO_DOCUMENTO_DS: $("#XID_TIPO_DOCUMENTO_DS").data("kendoComboBox").value(),
                XID_OFICIO_REFERENCIA: $("#XID_OFICIO_REFERENCIA").val().trim(),
                XID_INSPECCION: $("#XINSPECCION").val().trim(),
                XID_ACTIVIDAD_DS: $("#XID_ACTIVIDAD_DS").val().trim(),
                XID_TIPO_ACTIVIDAD_DS: $("#XID_TIPO_ACTIVIDAD_DS").val().trim(),
                XID_PERSONA_JURIDICA: $("#XID_PERSONA_JURIDICA").val().trim()
            }

            console.log(T_GENM_DOCUMENTO_DISCREPANCIA);

            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/DocumentoDiscrepancia/SaveDocumentoDiscrepancia',
                type: 'POST',
                data: JSON.stringify({ objTGenmDocumentoDiscrepancia: T_GENM_DOCUMENTO_DISCREPANCIA }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {

                    console.log(data);
                    if (!data.rpta) {
                        errorAddModelo("divErrorDocumentoDiscrepancia", "ulListaDocumentoDiscrepancia", data.errores);
                    } else {

                        $("#btnVerDocumentos").show();
                        ConsultaDiscrepancia();
                        cargarDocumentoDiscrepancia();
                        AgregarDocumento();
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
    else {
        bootbox.alert("Seleccione un registro de la tabla");
    }


});