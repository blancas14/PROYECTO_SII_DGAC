$(document).ready(function () {
    $(window).load(function () {

    });


    $("#FEC_OFICIO").kendoDatePicker();
    $("#FEC_OFICIO").kendoMaskedTextBox({
        mask: "00/00/0000"
    });

    $("#XID_TIPO_DOC_TRAMITE").css("width", "130px").kendoComboBox({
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

    $("#XID_ANO").css("width", "100px").kendoComboBox({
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

    

    $("#btnRegistrarEvaluacion").click(function () {
        if(ValidaPreRegistro()){
            if (EvaluaConincidencias()) {

                var xflg_presento = '';
                var flg_presento = '';
                
                if ($("#ORDEN").val() == '2') {
                    if ($('#RbtnPresento').is(':checked') == true) {
                        xflg_presento = '1';
                        flg_presento = 'Presentó';
                    }
                    else if ($('#RbtnNoPresento').is(':checked') == true) {
                        xflg_presento = '0';
                        flg_presento = 'No Presentó';
                    }
                }
                else {
                    if ($('#RbtnSatisfactorio').is(':checked') == true) {
                        xflg_presento = '1';
                        flg_presento = 'Satisfactorio';
                    }
                    else if ($('#RbtnInsatisfactorio').is(':checked') == true) {
                        xflg_presento = '2';
                        flg_presento = 'Insatisfactorio';
                    }
                    else if ($('#RbtnNoCumple').is(':checked') == true) {
                        xflg_presento = '3';
                        flg_presento = 'No Cumple';
                    }
                }
                

                $("#divGridItems")
                                       .data("kendoGrid")
                                       .dataSource
                                       .insert({
                                           XID_AREA_EVALUACION: '0',
                                           DESC_AREA_EVALUACION: $("#DESC_AREA_EVALUACION").html(),
                                           XID_ITEM_GIRO_AREA: $('#XID_ITEM_GIRO_AREA').val(),
                                           DESC_ITEM_EVALUACION: $("#DESC_ITEM").html(),
                                           XID_TIPO_DOC_TRAMITE: $("#XID_TIPO_DOC_TRAMITE").data("kendoComboBox").value(),
                                           NUM_DOC_TRAMITE: $("#NUM_DOC_TRAMITE").val(),
                                           XID_ANO: $("#XID_ANO").data("kendoComboBox").value(),
                                           STR_NUM_DOC_TRAMITE: $("#XID_TIPO_DOC_TRAMITE").data("kendoComboBox").text() + ' ' + $("#NUM_DOC_TRAMITE").val() + '-' + $("#XID_ANO").data("kendoComboBox").text(),
                                           STR_FEC_OFICIO: $("#FEC_OFICIO").val(),
                                           RESUMEN_RESPUESTA: $("#RESUMEN_RESPUESTA").val(),
                                           FLG_PRESENTO: xflg_presento,
                                           XFLG_PRESENTO: flg_presento
                                       });

                var Count_Row = $("#divGridItems").data("kendoGrid").dataSource.data().length;
                var msms = Count_Row + ' Items';

                $("#lblCantItems").html(msms);
                $("#contenedor").modal('hide');
                
            }
        }
    });

    
    
});



function EvaluaConincidencias() {
    var objData = [];
    var flg = true;

    var _registro = $("#XID_ITEM_GIRO_AREA").val();
    var gridItemsEvalluacion = $("#divGridItems").data("kendoGrid").dataSource.data();
    var dato = '';
    var cont = 0;
    
    $.each(gridItemsEvalluacion, function (index, item) {
        dato = item.XID_ITEM_GIRO_AREA;
        console.log(dato);
        if (_registro == dato) cont++;
    });

    if (cont > 0) {
        flg = false
        objData.push({ "XID_ITEM_GIRO_AREA": [{ ErrorMessage: "El Item ya se encuentra evaluado" }] })
    };

    if (flg) {
        $("#divErrorPreRegistro").hide();
    }
    else {
        $("#divErrorPreRegistro").html('<strong>No se puede grabar</strong><ul id="ulListarrorPreRegistro"></ul>');
        errorAddJS("divErrorPreRegistro", "ulListarrorPreRegistro", objData);
    }

    return flg;
}


function ValidaPreRegistro() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#XID_TIPO_DOC_TRAMITE").data("kendoComboBox").value() == null || $("#XID_TIPO_DOC_TRAMITE").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_DOC_TRAMITE_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_DOC_TRAMITE": [{ ErrorMessage: "Debe seleccionar un tipo de trámite" }] })
    }

    if ($("#NUM_DOC_TRAMITE").val().trim() == "") {
        flg = false;
        objData.push({ "NUM_DOC_TRAMITE": [{ ErrorMessage: "Debe ingresar el numero del Oficio" }] })
    }

    if ($("#XID_ANO").data("kendoComboBox").value() == null || $("#XID_ANO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_ANO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_ANO": [{ ErrorMessage: "Debe seleccionar un año" }] })
    }

    if ($("#FEC_OFICIO").val().trim() != "" && ($("#FEC_OFICIO").data("kendoDatePicker").value() == null || $("#FEC_OFICIO").val() == '01/01/1900')) {
        flg = false;
        $("#FEC_OFICIO").parents("span").addClass("valError");
        objData.push({ "FEC_OFICIO": [{ ErrorMessage: "Debe ingresar una fecha valida para el oficio" }] })
    }
    if (!$('input[name=FLG_PRESENTO]:checked').val()) {
        flg = false;
        objData.push({ "FLG_PRESENTO": [{ ErrorMessage: "Debe asignar una evaluación" }] })
    }

    if (flg) {
        $("#divErrorPreRegistro").hide();
    }
    else {
        $("#divErrorPreRegistro").html('<strong>No se puede registrar</strong><ul id="ulListarrorPreRegistro"></ul>');
        errorAddJS("divErrorPreRegistro", "ulListarrorPreRegistro", objData)
    }

    return flg;
}




