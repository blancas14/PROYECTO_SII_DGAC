$(document).ready(function () {

    $(window).load(function () {
    });

    

    $('#FLG_ACEP_ESPECIALIDAD').bootstrapToggle({
        on: 'Si corresponde',
        off: 'No corresponde'
    });

    $("#FLG_ACEP_ESPECIALIDAD").change(function () {
        if ($(this).prop("checked") == true) {
            $("#XID_DPROGRAMA_CAPACITACION").data("kendoMultiSelect").enable(true);
        } else {
            $("#XID_DPROGRAMA_CAPACITACION").data("kendoMultiSelect").enable(false);
        }
        
        $("#XID_DPROGRAMA_CAPACITACION").data("kendoMultiSelect").value('');
    });


    $("#XID_DPROGRAMA_CAPACITACION").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#XID_DPROGRAMA_CAPACITACION").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }
        }
    });

    $("#XID_DPROGRAMA_CAPACITACION").data("kendoMultiSelect").enable(false);

    $("#GuardarCat").on("click", function () {

        if (ValidaSaveCategorizacion()) {

            var ListBandeja = [];
            
            var grid = $("#div_GridCursos>div").data("kendoGrid");
            var selectedRows = $(".k-state-selected", "#div_GridCursos");
            var selectedItem = grid.dataItem(selectedRows[0]);
            //console.log(selectedItem);
            if (selectedItem != undefined) {

                //console.log(checkedIds);
                //ajaxGrid.Refresh();
                //ajaxGrid_Cat.Refresh_Cat();

                $.each(checkedIds, function (index, item) {

                    var T_GENM_CAPACITACION_PERSONAL = {
                        ID_CAPACITACION_PERSONAL: 0,
                        XID_CAPACITACION_PERSONAL: item.XID_CAPACITACION_PERSONAL
                    }
                    ListBandeja.push(T_GENM_CAPACITACION_PERSONAL);
                });

                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/ProgramaCapacitacion/SaveCategorización',
                    type: 'POST',
                    data: JSON.stringify({
                        ListBandeja: ListBandeja,
                        XID_CATEGORIA_CAPACITACION: $("#XID_CATEGORIA_CAPACITACION").val(),
                        XID_DPROGRAMA_CAPACITACION: $.trim($("#XID_DPROGRAMA_CAPACITACION").data("kendoMultiSelect").value().join()),
                        XID_TRABAJADOR: $("#XID_TRABAJADOR").val()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        console.log(data);
                        if (!data.rpta) {
                            errorAddModelo("divErrorCategorizacion", "ulListaErrorCategorizacion", data.errores);
                        } else {

                            $("#contenedor").modal('hide');
                            Refresh_Grids();
                        }

                        desbloqObject();

                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    console.log("Request Failed: " + err);
                    desbloqObject();
                });

            }
            else {
                bootbox.alert("Seleccione almenos un curso");
            }

            

        }

    });

});


function ValidaSaveCategorizacion() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

        if ($('#FLG_ACEP_ESPECIALIDAD').prop("checked") == true) {
            console.log($("#XID_DPROGRAMA_CAPACITACION").data("kendoMultiSelect").value());

            if ($("#XID_DPROGRAMA_CAPACITACION").data("kendoMultiSelect").value() == null || $("#XID_DPROGRAMA_CAPACITACION").data("kendoMultiSelect").value() == "") {
                flg = false;
                $('[aria-owns="XID_DPROGRAMA_CAPACITACION_taglist XID_DPROGRAMA_CAPACITACION_listbox"]').parent("div").addClass("valError");
                objData.push({ "XID_DPROGRAMA_CAPACITACION": [{ ErrorMessage: "Debe seleccionar tipo inspeccion" }] })
            }
        } 
        if (flg) {
            $("#divErrorCategorizacion").hide();
        }
        else {
            $("#divErrorCategorizacion").html('<strong>No se puede grabar</strong><ul id="ulListaErrorCategorizacion"></ul>');
            errorAddJS("divErrorCategorizacion", "ulListaErrorCategorizacion", objData)
        }

        return flg;
};