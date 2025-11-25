$(function () {
    $(".kComboBox").css("width", "100%").kendoComboBox({
        filter: "contains"
    });

    $("#frmInvestigador").submit(function (e) {
        e.preventDefault();
        if ($("#XID_INVESTIGADOR_CIAA").data('kendoComboBox').selectedIndex <= 0) {
            $("#rptInvestigador").html("");
            return;
        }
        var xid_investigador_ciaa = $("#XID_INVESTIGADOR_CIAA").val();
        $("#rptInvestigador").report("/Investigador/AjaxReportInvestigador", { XID_INVESTIGADOR_CIAA: xid_investigador_ciaa });
    });
});

(function ($) {
    $.fn.report = function (url, data) {
        _this = this;
        $.ajax({
            type: "POST",
            url: url,
            data: data,
            beforeSend: function () {
                $(_this).block({ message: '<img src="/Content/images/loading.gif">', css: { border: 'none', background: 'transparent' }, baseZ: 2000 });
            },
            success: function (data) {
                if (!data.Rpta) {
                    $(_this).html("");
                    $(_this).unblock();
                    return;
                }
                $(_this).html('<iframe src="/Content/Reporte/rptInterface.aspx?NOMREPORT=' + data.Reporte + '" style="width:100%; height : 600px;border:thin;"></iframe>');
                $(_this).unblock();
            },
            error: function () {
                $(_this).html("");
            }
        });
    };
})(jQuery);