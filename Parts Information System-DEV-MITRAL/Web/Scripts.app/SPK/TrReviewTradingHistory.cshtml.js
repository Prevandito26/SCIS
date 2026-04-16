var $table = $('#tableGrid');

(function () {
    // ====== state dari server ======
    var myRole = null;        // string persis dari mt_user.Employee_Role
    var isSuperAdmin = false; // boolean
    var tradingView = 'All';  // 'Yes' | 'No' | 'All' (server juga sudah filter datanya)

    // ====== util base url ======
    function rootUrl() {
        // kalau app define base root, pakai itu, selainnya empty
        if (window.myApp && typeof window.myApp.root === 'string' && window.myApp.root.length) {
            return window.myApp.root.replace(/\/+$/, '');
        }
        return '';
    }

    // ====== fetch role user ======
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

    // ====== ajax helper utk aksi ======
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

    // ====== status helpers ======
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

        // Submitted → Waiting Approval SCCP Allor
        if (s === 'submitted' || s === 'submit') return 'Waiting Review SCCP Allor';

        // Approval 1 → SCCP Sourcing
        if (s === 'approval 1' || s === 'approval1' || s === 'approval 1st' || s === 'approval1st')
            return 'Waiting Review SCCP Sourcing';

        // Revised → Waiting Revise
        if (s === 'revised' || s === 'revise' || s === 'need revise' || s === 'need revision')
            return 'Waiting Revise';

        if (s === 'approval 2') return 'Waiting Approval SCCP Sourcing Lead';
        if (s === 'completed') return 'SPK Completed';

        if (s === 'complete without spk') return 'Completed';

        return raw || '';
    }

    function statusFormatter(value) {
        return mapStatusLabel(value);
    }

    // ====== RULES AKSI BERDASARKAN ROLE ======
    function isSubmitted(row) {
        return normalizeStatus(row && row.Status) === 'submitted';
    }
    function isApproval1(row) {
        // dukung variasi "approval 1", "approval1", dst
        var s = normalizeStatus(row && row.Status);
        return s.indexOf('approval 1') === 0 || s === 'approval1' || s === 'approval1st';
    }
    function isTradingYes(row) {
        return (String(row && row.Trading).trim().toLowerCase() === 'yes');
    }
    function isTradingNo(row) {
        return (String(row && row.Trading).trim().toLowerCase() === 'no');
    }

    // return true kalau tombol Approve/Reject boleh tampil untuk row ini
    function canActApproveReject(row) {
        if (isSuperAdmin) return true; // bebas

        var role = (myRole || '').toLowerCase();

        // PPSC Allor: hanya saat status 'Submitted'
        if (role === 'ppsc allor') {
            return isSubmitted(row);
        }

        // SCCP Sourcing Trading: hanya 'Approval 1' dan Trading == Yes
        if (role === 'sccp sourcing trading') {
            return isApproval1(row) && isTradingYes(row);
        }

        // SCCP Sourcing Non Trading: hanya 'Approval 1' dan Trading == No
        if (role === 'sccp sourcing non trading') {
            return isApproval1(row) && isTradingNo(row);
        }

        // Sourcing Lead (Trading/Non Trading): hanya view
        if (role === 'sourcing lead trading' || role === 'sourcing lead non trading') {
            return false;
        }

        // default aman: view only
        return false;
    }

    /* ====== Approve / Reject ====== */
    function approveThis(id) {
        // 1) cek validasi server terlebih dahulu
        $.getJSON(rootUrl() + '/SPK/TrApproverValidateReady/' + id + '?action=verify', function (res) {
            if (!res || res.ok !== true) {
                var msgs = (res && res.errors && res.errors.length)
                    ? ('<ul style="text-align:left;margin-left:18px;">' + res.errors.map(function (e) { return '<li>' + e + '</li>'; }).join('') + '</ul>')
                    : '<p>Validation failed.</p>';
                swal({ title: "Cannot Approve", text: msgs, type: "error", html: true });
                return;
            }

            // 2) konfirmasi approve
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
                postAction('/SPK/TrApproverApproveById', { id: id });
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
            postAction('/SPK/TrApproverRejectById', { id: id });
        });
    }

    /* ====== Action buttons (dinamis per row) ====== */
    function operateFormatterForRow(row) {
        var btn = [];
        btn.push('<div class="btn-group">');
        // Review selalu ada
        btn.push('<button type="button" class="btn btn-default review" title="Review"><i class="fa fa-search-plus"></i></button>');
        // Approve / Reject mengikuti role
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
            if (!canActApproveReject(row)) return; // guard FE
            approveThis(row.ID);
        },
        'click .reject': function (e, v, row) {
            if (!canActApproveReject(row)) return; // guard FE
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

    // ====== bootstrapTable init (server-side native, tanpa pis.table) ======
    function initTable() {
        $table.bootstrapTable({
            url: rootUrl() + '/SPK/TrReviewTradingHistoryPageXt',
            method: 'get',

            // Server-side
            sidePagination: 'server',
            pagination: true,
            search: true,
            pageSize: 5,

            // ✅ default sort FE: ID DESC (ditampilkan di header & dipakai saat first load)
            sortName: 'ID',
            sortOrder: 'desc',

            // UI/UX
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

            // ✅ kirim fallback ke BE kalau params.sort/order belum ada
            queryParams: function (params) {
                return {
                    limit: params.limit,
                    offset: params.offset,
                    search: params.search || '',
                    keyword: params.search || '',   // kompatibilitas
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
                // (opsional) tandai sortable meski hidden — aman untuk server-side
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
                { field: 'Request_Type', title: 'SN', halign: 'center', align: 'left', sortable: true }
            ]
        });


        // tombol refresh (di toolbar)
        $(document).on('click', '[name="refresh"]', function () {
            $table.bootstrapTable('refresh', { silent: true });
        });

        // modal hooks
        $.ajaxSetup({ cache: false });
        $("a[data-modal]").on("click", function () {
            $('#myModalContent').load(this.href, function () {
                $('#myModalPlace').modal({ keyboard: true }, 'show');
                bindForm(this);
            });
            return false;
        });
    }

    // ====== start ======
    $(function () {
        fetchMyRole(initTable);
    });

    // ====== modal form binder (tetap) ======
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
