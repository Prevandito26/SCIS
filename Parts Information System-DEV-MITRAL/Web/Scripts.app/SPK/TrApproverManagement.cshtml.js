var $table = $('#tableGrid');

(function () {
    var myRole = null;
    var isSuperAdmin = false;
    var tradingView = 'All';

    function rootUrl() {
        if (window.myApp && typeof window.myApp.root === 'string' && window.myApp.root.length) {
            return window.myApp.root.replace(/\/+$/, '');
        }
        return '';
    }

    function fetchMyRole(done) {
        $.getJSON(rootUrl() + '/SPK/TrApproverMyRole', function (res) {
            if (res && res.ok) {
                myRole = (res.role || '').trim();
                isSuperAdmin = !!res.isSuperAdmin;
                tradingView = res.tradingView || 'All';
            } else {
                myRole = null;
                isSuperAdmin = false;
                tradingView = 'All';
            }
            if (typeof done === 'function') done();
        }).fail(function () {
            myRole = null;
            isSuperAdmin = false;
            tradingView = 'All';
            if (typeof done === 'function') done();
        });
    }

    function postAction(url, payload, onDone) {
        $.ajax({
            type: "POST",
            url: rootUrl() + url,
            data: payload || {},
            dataType: "json",
            beforeSend: function () {
                $('.fixed-table-toolbar').hide();
                $('.fixed-table-loading').show();
            },
            complete: function () {
                $('.fixed-table-toolbar').show();
                $('.fixed-table-loading').hide();
            },
            success: function (d) {
                if (d && d.Msg) sAlert('Success', d.Msg, 'success');
                if (typeof onDone === 'function') onDone(d);
                $("[name=refresh]").trigger('click');
            },
            error: function (jqXHR) {
                sAlert('Error', jqXHR.status + " " + jqXHR.statusText, "error");
            }
        });
    }

    function ensureRemarksModal() {
        var $m = $('#approverRemarksModal');
        if ($m.length) return $m;
        var html =
            '<div class="modal fade" id="approverRemarksModal" tabindex="-1" role="dialog">' +
            '  <div class="modal-dialog" role="document">' +
            '    <div class="modal-content">' +
            '      <div class="modal-header">' +
            '        <button type="button" class="close" data-dismiss="modal" aria-label="Close"><span aria-hidden="true">&times;</span></button>' +
            '        <h4 class="modal-title"><span id="remarksModalTitle">Remarks</span></h4>' +
            '      </div>' +
            '      <div class="modal-body">' +
            '        <div class="form-group">' +
            '          <label>Remarks</label>' +
            '          <textarea id="remarksText" class="form-control" rows="4" placeholder="Tulis keterangan di sini..."></textarea>' +
            '        </div>' +
            '      </div>' +
            '      <div class="modal-footer">' +
            '        <button type="button" class="btn btn-default" data-dismiss="modal">Cancel</button>' +
            '        <button type="button" class="btn btn-primary" id="btnRemarksOk">OK</button>' +
            '      </div>' +
            '    </div>' +
            '  </div>' +
            '</div>';
        $m = $(html).appendTo('body');
        return $m;
    }

    function openRemarks(title, callback) {
        var $m = ensureRemarksModal();
        $('#remarksModalTitle').text(title + ' - Remarks');
        $('#remarksText').val('');
        $m.off('click', '#btnRemarksOk').on('click', '#btnRemarksOk', function () {
            var txt = ($('#remarksText').val() || '').trim();
            $m.modal('hide');
            if (typeof callback === 'function') callback(txt);
        });
        $m.modal({ backdrop: 'static', keyboard: false });
    }

    function normalizeStatus(raw) {
        if (!raw && raw !== 0) return '';
        var s = String(raw).trim().toLowerCase();
        s = s.replace(/\s+/g, ' ').replace(/[_\-]+/g, ' ');
        s = s.replace(/[^a-z0-9 ]+/g, '');
        s = s.replace(/\s+/g, ' ').trim();
        return s;
    }

    function mapStatusLabel(raw) {
        var s = normalizeStatus(raw);
        if (s === 'submitted' || s === 'submit') return 'Waiting Review PPSC Allor';
        if (s === 'approval 1' || s === 'approval1' || s === 'approval 1st' || s === 'approval1st')
            return 'Waiting Review SCCP Sourcing';
        if (s === 'revised' || s === 'revise' || s === 'need revise' || s === 'need revision')
            return 'Waiting Revision';
        if (s === 'approval 2') return 'Waiting Approval SCCP Sourcing Lead';
        if (s === 'completed') return 'SPK Completed';
        if (s === 'complete without spk') return 'Completed';
        return raw || '';
    }

    function statusFormatter(value) {
        return mapStatusLabel(value);
    }

    function isSubmitted(row) {
        return normalizeStatus(row && row.Status) === 'submitted';
    }
    function isApproval1(row) {
        var s = normalizeStatus(row && row.Status);
        return s.indexOf('approval 1') === 0 || s === 'approval1' || s === 'approval1st';
    }
    function isTradingYes(row) {
        return (String(row && row.Trading).trim().toLowerCase() === 'yes');
    }
    function isTradingNo(row) {
        return (String(row && row.Trading).trim().toLowerCase() === 'no');
    }

    function canActApproveReject(row) {
        var statusLabel = mapStatusLabel(row && row.Status);
        if (statusLabel === 'Waiting Approval SCCP Sourcing Lead') return false;

        if (isSuperAdmin) return true;
        var role = (myRole || '').toLowerCase();
        if (role === 'ppsc allor') {
            return isSubmitted(row);
        }
        if (role === 'sccp sourcing trading') {
            return isApproval1(row) && isTradingYes(row);
        }
        if (role === 'sccp sourcing non trading') {
            return isApproval1(row) && isTradingNo(row);
        }
        if (role === 'sourcing lead trading' || role === 'sourcing lead non trading') {
            return false;
        }
        return false;
    }



    function approveThis(id) {
        $.getJSON(rootUrl() + '/SPK/TrApproverValidateReady/' + id + '?action=verify', function (res) {
            if (!res || res.ok !== true) {
                var msgs = (res && res.errors && res.errors.length)
                    ? ('<ul style="text-align:left;margin-left:18px;">' + res.errors.map(function (e) { return '<li>' + e + '</li>'; }).join('') + '</ul>')
                    : '<p>Validation failed.</p>';
                swal({ title: "Cannot Approve", text: msgs, type: "error", html: true });
                return;
            }

            swal({
                title: "Approve this item?",
                type: "warning",
                showCancelButton: true,
                confirmButtonColor: "#16a34a",
                confirmButtonText: "Approve",
                cancelButtonText: "Cancel",
                closeOnConfirm: false,
                closeOnCancel: true
            }, function (ok) {
                if (!ok) return;
                sweetAlert.close();
                openRemarks('Approve', function (remarks) {
                    postAction('/SPK/TrApproverApproveById', { id: id, remarks: remarks });
                });
            });
        }).fail(function (jqXHR) {
            sAlert('Error', jqXHR.status + " " + jqXHR.statusText, "error");
        });
    }

    function rejectThis(id) {
        swal({
            title: "Reject this item?",
            type: "warning",
            showCancelButton: true,
            confirmButtonColor: "#dc2626",
            confirmButtonText: "Reject",
            cancelButtonText: "Cancel",
            closeOnConfirm: false,
            closeOnCancel: true
        }, function (ok) {
            if (!ok) return;
            sweetAlert.close();
            openRemarks('Reject', function (remarks) {
                if (!remarks) {
                    sAlert('Warning', 'Remarks wajib diisi untuk reject.', 'warning');
                    return;
                }
                postAction('/SPK/TrApproverRejectById', { id: id, remarks: remarks });
            });
        });
    }

    function operateFormatterForRow(row) {
        var btn = [];
        btn.push('<div class="btn-group">');
        if (canActApproveReject(row)) {
            btn.push('<button type="button" class="btn btn-success approve" title="Approve"><i class="fa fa-check"></i></button>');
        }
        btn.push('<button type="button" class="btn btn-default review" title="View"><i class="fa fa-search-plus"></i></button>');
        if (canActApproveReject(row)) {
            btn.push('<button type="button" class="btn btn-danger reject" title="Reject"><i class="fa fa-times"></i></button>');
        }
        btn.push('</div>');
        return btn.join('');
    }


    if ($('.editRecord').length === 0) {
        $('<a class="editRecord" href="#" data-modal="true" style="display:none"></a>').appendTo('.toolbar');
    }

    window.operateEvents = {
        'click .review': function (e, v, row) {
            $(".editRecord")
                .attr('href', rootUrl() + '/SPK/TrApproverManagementEdit/' + row.ID)
                .trigger('click');
        },
        'click .approve': function (e, v, row) {
            if (!canActApproveReject(row)) return;
            approveThis(row.ID);
        },
        'click .reject': function (e, v, row) {
            if (!canActApproveReject(row)) return;
            rejectThis(row.ID);
        }
    };
    function parseNetDate(v) {
        if (!v) return null;
        if (typeof v === 'string') {
            var m = /\/Date\((\d+)([+-]\d{4})?\)\//.exec(v);
            if (m) return new Date(parseInt(m[1], 10));
            var d = new Date(v);
            if (!isNaN(d)) return d;
        }
        if (typeof v === 'number') {
            var d2 = new Date(v);
            if (!isNaN(d2)) return d2;
        }
        return null;
    }
    function dateFormatter(value) {
        var d = parseNetDate(value);
        if (!d) return '';
        return d.toLocaleDateString('en-GB', {
            day: '2-digit',
            month: 'short',
            year: 'numeric'
        });
    }

    function dateSorter(a, b) {
        var da = parseNetDate(a), db = parseNetDate(b);
        var va = da ? da.getTime() : 0;
        var vb = db ? db.getTime() : 0;
        return va - vb;
    }

    $('<style>.sn-merge-scroller{display:block;overflow-x:auto;white-space:nowrap;width:100%;-webkit-overflow-scrolling:touch}</style>').appendTo('head');

    function escapeHtml(s) { var m = { '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }; return String(s == null ? '' : s).replace(/[&<>"']/g, function (c) { return m[c]; }); }

    function snMergeFormatter(value) { var v = value == null ? '' : value; return '<div class="sn-merge-scroller" title="' + escapeHtml(v) + '">' + escapeHtml(v) + '</div>'; }

    function initTable() {
        $table.bootstrapTable({
            url: rootUrl() + '/SPK/TrApproverManagementPageXt',
            method: 'get',
            sidePagination: 'server',
            pagination: true,
            search: true,
            pageSize: 5,
            sortName: 'ID',
            sortOrder: 'desc',
            cache: false,
            striped: true,
            clickToSelect: true,
            reorderableColumns: true,
            toolbar: '.toolbar',
            toolbarAlign: 'left',
            showColumns: true,
            showRefresh: true,
            smartDisplay: false,
            uniqueId: 'ID',
            queryParams: function (params) {
                return {
                    limit: params.limit,
                    offset: params.offset,
                    search: params.search || '',
                    keyword: params.search || '',
                    sort: (params.sort && params.sort.length ? params.sort : 'ID'),
                    order: (params.order && params.order.length ? params.order : 'desc')
                };
            },
            columns: [
                {
                    field: 'action',
                    title: 'Action',
                    width: '220px',
                    align: 'center',
                    formatter: function (value, row) { return operateFormatterForRow(row); },
                    events: operateEvents
                },
                { field: 'ID', visible: false, sortable: true },
                { field: 'SPK_Number', title: 'Work Order Request Number', halign: 'center', align: 'left', sortable: true },
                { field: 'Project_Name', title: 'Project Name', halign: 'center', align: 'left', sortable: true },
                { field: 'Customer_Name', title: 'Customer Name', halign: 'center', align: 'left', sortable: true },
                { field: 'Type_Product', title: 'Type Product', halign: 'center', align: 'left', sortable: true },
                {
                    field: 'Start_Date',
                    title: 'Start Date',
                    halign: 'center',
                    align: 'left',
                    sortable: true,
                    formatter: dateFormatter,
                    sorter: dateSorter
                },
                {
                    field: 'End_Date',
                    title: 'End Date',
                    halign: 'center',
                    align: 'left',
                    sortable: true,
                    formatter: dateFormatter,
                    sorter: dateSorter
                },
                { field: 'PIC', title: 'Requestor', halign: 'center', align: 'left', sortable: true },
                {
                    field: 'Status',
                    title: 'Status',
                    halign: 'center',
                    align: 'left',
                    sortable: true,
                    searchable: true,
                    searchFormatter: true,
                    formatter: statusFormatter
                },
                { field: 'SN_Merge', title: 'SN', halign: 'center', align: 'left', sortable: true, formatter: snMergeFormatter }
            ]
        });

        $(document).on('click', '[name="refresh"]', function () {
            $table.bootstrapTable('refresh', { silent: true });
        });

        $.ajaxSetup({ cache: false });
        $("a[data-modal]").on("click", function () {
            $('#myModalContent').load(this.href, function () {
                $('#myModalPlace').modal({ keyboard: true }, 'show');
                bindForm(this);
            });
            return false;
        });
    }

    $(function () {
        fetchMyRole(initTable);
    });

    window.bindForm = function (dialog) {
        $('form', dialog).submit(function () {
            $('#progress').show();
            $.ajax({
                url: this.action,
                type: this.method,
                data: $(this).serialize(),
                success: function (result) {
                    if (result.Status == 0) {
                        if (result.Msg != undefined) sAlert('Success', result.Msg, 'success');
                        $('#myModalPlace').modal('hide');
                        $('#progress').hide();
                        $("[name=refresh]").trigger('click');
                    } else {
                        if (result.Msg != undefined) sAlert('Failed', result.Msg, 'error');
                        $('#progress').hide();
                    }
                },
                error: function (jqXHR) {
                    sAlert('Error', jqXHR.status + " " + jqXHR.statusText, "error");
                    $('#progress').hide();
                }
            });
            return false;
        });
    };
})();
