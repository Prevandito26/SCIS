(self.webpackChunk_N_E = self.webpackChunk_N_E || []).push([
  [931],
  {
    456: function (e, t, a) {
      Promise.resolve().then(a.bind(a, 3636));
    },
    3636: function (e, t, a) {
      'use strict';
      a.r(t),
        a.d(t, {
          default: function () {
            return z;
          },
        });
      var i = a(7437),
        n = a(1205),
        l = a(2167);
      function s(e) {
        let { children: t, className: a = '', ...n } = e;
        return (0, i.jsx)('div', {
          ...n,
          className: 'w-[85%] max-w-[1500px] mx-auto '.concat(a),
          children: t,
        });
      }
      var r = a(1396),
        o = a.n(r),
        d = a(679),
        c = a.n(d),
        u = a(2265);
      function h(e) {
        let { scrollData: t } = e,
          {
            sectionTransformY: a,
            objLeftTransformX: r,
            objRightTransformX: d,
          } = t,
          [h, x] = (0, u.useState)([
            {
              id: 1,
              text: 'Master EMCS',
              showSubmenu: !1,
              link: '',
              submenu: [
                { text: 'Superior', link: '/EMCS/SuperiorList' },
                { text: 'Incoterms', link: '/EMCS/IncotermsList' },
                { text: 'KPPBC', link: '/EMCS/Kppbc' },
                { text: 'Kurs', link: '/EMCS/Kurs' },
              ],
            },
            {
              id: 1,
              text: 'Detail Tracking',
              showSubmenu: !1,
              link: '/EMCS/DetailsTracking',
              submenu: [],
            },
            {
              id: 1,
              text: 'Notification',
              showSubmenu: !1,
              link: '/EMCS/Notification',
              submenu: [],
            },
            {
              id: 1,
              text: 'About EMCS',
              showSubmenu: !1,
              link: '#',
              submenu: [],
            },
          ]),
          p = (e) => {
            x((t) =>
              t.map((t, a) => {
                var i;
                return {
                  ...t,
                  showSubmenu:
                    a === e &&
                    null !== (i = t.submenu) &&
                    void 0 !== i &&
                    !!i.length &&
                    !t.showSubmenu,
                };
              })
            );
          },
          m = {
            hidden: {
              clipPath: 'inset(0% 0% 100% 0%)',
              transition: { duration: 0.5, transition: { type: 'spring' } },
            },
            visible: {
              clipPath: 'inset(0% 0% 0% 0%)',
              transition: { duration: 0.5, transition: { type: 'spring' } },
            },
            exit: (e) => ({
              clipPath: 'inset(0% 0% 100% 0%)',
              transition: { duration: 0.5, transition: { type: 'spring' } },
            }),
          },
          g = {
            hidden: { y: 20, opacity: 0 },
            visible: (e) => ({
              y: 0,
              opacity: 1,
              transition: {
                duration: 0.5,
                delay: 0.2 * e,
                transition: { type: 'spring' },
              },
            }),
            exit: (e) => ({
              y: -20,
              opacity: 0,
              transition: { duration: 0.4, transition: { type: 'spring' } },
            }),
          };
        return (0, i.jsxs)(i.Fragment, {
          children: [
            (0, i.jsx)('section', {
              className: 'w-full h-[484px] -mt-[500px] relative z-40',
              children: (0, i.jsxs)(s, {
                className:
                  'relative h-full flex justify-center items-center flex-col bg-radial-white overflow-hidden rounded-t-3xl',
                children: [
                  (0, i.jsxs)('div', {
                    className: 'text-center text-black py-8 relative z-[10]',
                    children: [
                      (0, i.jsxs)('h1', {
                        className: 'text-[42px] font-[600] '.concat(
                          c().className
                        ),
                        children: [
                          'One Team ',
                          (0, i.jsx)('span', {
                            className: 'text-yellow-600',
                            children: 'One Goal',
                          }),
                        ],
                      }),
                      (0, i.jsx)('p', {
                        className: 'font-light',
                        children:
                          'Different Role, Different Task, Different Function, but we are The A Team',
                      }),
                    ],
                  }),
                  (0, i.jsx)(n.E.div, {
                    style: { y: a, scale: 1.8 },
                    className:
                      'w-full h-full relative bottom-0 bg-no-repeat bg-center bg-contain z-[10] bg-footer-people',
                  }),
                  (0, i.jsx)(n.E.div, {
                    style: { x: r },
                    className:
                      'absolute h-full w-full left-0 top-0 bg-no-repeat z-[2] bg-footer-obj-left',
                  }),
                  (0, i.jsx)(n.E.div, {
                    style: { x: d },
                    className:
                      'absolute h-[1000px] w-[1000px] left-[75%] -top-[85%] bg-no-repeat z-[2] bg-radial-white bg-contain bg-footer-obj-right',
                  }),
                  (0, i.jsx)('div', {
                    className:
                      'absolute h-[800px] w-[800px] blur-3xl -bottom-[400px] bg-white rounded-full z-[3]',
                  }),
                  (0, i.jsx)('div', {
                    className:
                      'absolute h-[1148px] w-[1148px] blur-3xl -bottom-[500px] bg-radial-white rounded-full z-[2]',
                  }),
                ],
              }),
            }),
            (0, i.jsxs)('footer', {
              className: 'w-full py-16 bg-light-dark z-10',
              children: [
                (0, i.jsxs)(s, {
                  children: [
                    (0, i.jsxs)('div', {
                      className: 'mb-8',
                      children: [
                        (0, i.jsx)('h1', {
                          className: 'text-[28px] font-bold',
                          children: 'EMCS',
                        }),
                        (0, i.jsx)('p', {
                          className: 'text-lg font-light',
                          children:
                            'Designed to make the process and managing of export more quickly, easily and effectively',
                        }),
                      ],
                    }),
                    (0, i.jsxs)('div', {
                      className: 'relative text-lg flex gap-4 items-center',
                      children: [
                        (0, i.jsx)('span', {
                          className: 'text-yellow-300 min-w-[120px] font-[700]',
                          children: 'More Menu :',
                        }),
                        h.map((e, t) => {
                          var a;
                          return (0, i.jsxs)(
                            u.Fragment,
                            {
                              children: [
                                (null === (a = e.submenu) || void 0 === a
                                  ? void 0
                                  : a.length) < 1
                                  ? (0, i.jsx)(
                                      o(),
                                      {
                                        href: e.link,
                                        className:
                                          'select-none text-base font-[600] hover:text-slate-200',
                                        children: e.text,
                                      },
                                      'footersubmenulink' + t
                                    )
                                  : (0, i.jsx)(
                                      'span',
                                      {
                                        onClick: () => p(t),
                                        className:
                                          '\n                        cursor-pointer select-none text-base font-[600] hover:text-slate-200\n                        '.concat(
                                            e.showSubmenu
                                              ? 'underline underline-offset-4'
                                              : 'no-underline',
                                            '\n                        '
                                          ),
                                        children: e.text,
                                      },
                                      'footermenutext' + t
                                    ),
                                t < h.length - 1 &&
                                  (0, i.jsx)(
                                    'span',
                                    {
                                      className: 'text-gray-500',
                                      children: '|',
                                    },
                                    'footerparentmenudivider' + t
                                  ),
                              ],
                            },
                            t
                          );
                        }),
                      ],
                    }),
                    h.map((e, t) => {
                      var a;
                      return (0, i.jsx)(
                        l.M,
                        {
                          mode: 'wait',
                          initial: !1,
                          custom: t,
                          children:
                            e.showSubmenu &&
                            (0, i.jsx)(
                              n.E.div,
                              {
                                variants: m,
                                initial: 'hidden',
                                animate: 'visible',
                                exit: 'exit',
                                className:
                                  'bg-transparent rounded-lg py-4 px-[136px] flex flex-wrap gap-4 items-center',
                                children:
                                  null === (a = e.submenu) || void 0 === a
                                    ? void 0
                                    : a.map((t, a) => {
                                        var l;
                                        return (0, i.jsxs)(i.Fragment, {
                                          children: [
                                            (0, i.jsx)(
                                              n.E.span,
                                              {
                                                variants: g,
                                                initial: 'hidden',
                                                animate: 'visible',
                                                exit: 'exit',
                                                custom: a,
                                                children: (0, i.jsx)(o(), {
                                                  href: t.link,
                                                  className:
                                                    'select-none text-base hover:text-slate-200',
                                                  children: t.text,
                                                }),
                                              },
                                              'footersubmenu-' + a
                                            ),
                                            a <
                                              (null === (l = e.submenu) ||
                                              void 0 === l
                                                ? void 0
                                                : l.length) -
                                                1 &&
                                              (0, i.jsx)(
                                                n.E.span,
                                                {
                                                  className: 'text-gray-500',
                                                  variants: g,
                                                  initial: 'hidden',
                                                  animate: 'visible',
                                                  exit: 'exit',
                                                  custom: a,
                                                  children: '|',
                                                },
                                                'footerdivider-' + a
                                              ),
                                          ],
                                        });
                                      }),
                              },
                              'footeritem-' + t
                            ),
                        },
                        t
                      );
                    }),
                  ],
                }),
                (0, i.jsx)('div', {
                  className: 'w-full h-[2px] mt-10 bg-divider',
                }),
                (0, i.jsx)(s, {
                  children: (0, i.jsxs)('div', {
                    className: 'w-full flex justify-between mt-4',
                    children: [
                      (0, i.jsx)('span', { children: 'IMEX Department' }),
                      (0, i.jsxs)('span', {
                        children: [
                          'Copyright \xa9',
                          new Date().getFullYear(),
                          ' PT Trakindo Utama. All Rights Reserved.',
                        ],
                      }),
                    ],
                  }),
                }),
              ],
            }),
          ],
        });
      }
      function x(e) {
        let { children: t, type: a = 'primary', size: n = 'md', ...l } = e;
        return (0, i.jsx)('button', {
          ...l,
          className: 'font-bold text-black hover:opacity-80 '
            .concat(
              { primary: 'bg-primary', secondary: 'bg-secondary' }[a],
              ' '
            )
            .concat(
              { sm: 'p-2 w-[150px]', md: 'p-2 w-[180px]', lg: 'p-2 w-[220px]' }[
                n
              ],
              ' '
            )
            .concat(l.className),
          children: t,
        });
      }
      var p = a(6691),
        m = a.n(p);
      function g(e) {
        let {
            src: t,
            alt: a = '',
            className: n,
            type: l = 'default',
            ...s
          } = e,
          [r, o] = (0, u.useState)(!0),
          d = {
            simple: { loading: 'blur-sm', loaded: 'blur-0' },
            default: {
              loading: 'scale-110 blur-2xl grayscale',
              loaded: 'scale-100 blur-0 grayscale-0',
            },
            'no-effect': { loading: 'blur-0', loaded: 'blur-0' },
          };
        return (0, i.jsx)(m(), {
          alt: a,
          src: t,
          fill: !0,
          style: { objectFit: 'cover' },
          className:
            '\n                object-cover duration-700 ease-in-out group-hover:opacity-75\n                '
              .concat(r ? d[l].loading : d[l].loaded, '\n                ')
              .concat(n, '\n                )'),
          onLoad: () => o(!1),
          ...s,
        });
      }
      function f(e) {
        let { width: t = 24, height: a = 16, ...n } = e;
        return (0, i.jsx)('svg', {
          width: t,
          height: a,
          viewBox: '0 0 54 16',
          fill: 'none',
          xmlns: 'http://www.w3.org/2000/svg',
          ...n,
          children: (0, i.jsx)('path', {
            d: 'M53.7071 8.70711C54.0976 8.31659 54.0976 7.68342 53.7071 7.2929L47.3431 0.928936C46.9526 0.538412 46.3195 0.538412 45.9289 0.928936C45.5384 1.31946 45.5384 1.95263 45.9289 2.34315L51.5858 8L45.9289 13.6569C45.5384 14.0474 45.5384 14.6805 45.9289 15.0711C46.3195 15.4616 46.9526 15.4616 47.3431 15.0711L53.7071 8.70711ZM-8.74228e-08 9L53 9L53 7L8.74228e-08 7L-8.74228e-08 9Z',
            fill: 'white',
            fillOpacity: '0.7',
          }),
        });
      }
      let b = (e) => {
        let { width: t = 20, height: a = 20, ...n } = e;
        return (0, i.jsxs)('svg', {
          style: { rotate: '180deg' },
          width: t,
          height: a,
          viewBox: '0 0 134 146',
          fill: 'white',
          xmlns: 'http://www.w3.org/2000/svg',
          ...n,
          children: [
            (0, i.jsx)('path', {
              d: 'M55.5 1H35L1.5 74L35 145.5H55.5L23.5 74L55.5 1Z',
              fill: 'white',
              stroke: 'white',
            }),
            (0, i.jsx)('path', {
              d: 'M95 1H74.5L41 74L74.5 145.5H95L63 74L95 1Z',
              fill: 'white',
              stroke: 'white',
            }),
            (0, i.jsx)('path', {
              d: 'M133 1H112.5L79 74L112.5 145.5H133L101 74L133 1Z',
              fill: 'white',
              stroke: 'white',
            }),
          ],
        });
      };
      function w(e) {
        let { width: t = 20, height: a = 20, ...n } = e;
        return (0, i.jsx)('svg', {
          width: '24',
          height: '25',
          viewBox: '0 0 24 25',
          fill: 'none',
          xmlns: 'http://www.w3.org/2000/svg',
          ...n,
          children: (0, i.jsx)('path', {
            d: 'M12 15.5V20.5M12 20.5H17M12 20.5H7M5.2 15.5H18.8C19.9201 15.5 20.4802 15.5 20.908 15.282C21.2843 15.0903 21.5903 14.7843 21.782 14.408C22 13.9802 22 13.4201 22 12.3V6.7C22 5.5799 22 5.01984 21.782 4.59202C21.5903 4.21569 21.2843 3.90973 20.908 3.71799C20.4802 3.5 19.9201 3.5 18.8 3.5H5.2C4.0799 3.5 3.51984 3.5 3.09202 3.71799C2.71569 3.90973 2.40973 4.21569 2.21799 4.59202C2 5.01984 2 5.57989 2 6.7V12.3C2 13.4201 2 13.9802 2.21799 14.408C2.40973 14.7843 2.71569 15.0903 3.09202 15.282C3.51984 15.5 4.07989 15.5 5.2 15.5Z',
            stroke: 'white',
            strokeWidth: '2',
            strokeLinecap: 'round',
          }),
        });
      }
      function y(e) {
        let { width: t = 20, height: a = 20, ...n } = e;
        return (0, i.jsx)('svg', {
          width: '24',
          height: '24',
          viewBox: '0 0 24 24',
          fill: 'none',
          xmlns: 'http://www.w3.org/2000/svg',
          ...n,
          children: (0, i.jsx)('path', {
            d: 'M8.21567 14.3925C8.75496 14.2734 9.09558 13.7396 8.97647 13.2003C8.85735 12.661 8.32362 12.3204 7.78433 12.4395L8.21567 14.3925ZM20 17.0002C20 17.2271 19.9007 17.5186 19.5683 17.8678C19.2311 18.2222 18.6958 18.5868 17.9578 18.9148C16.4844 19.5697 14.3789 20.0002 12 20.0002V22.0002C14.5917 22.0002 16.9861 21.5353 18.7701 20.7425C19.6608 20.3466 20.4435 19.8493 21.0171 19.2466C21.5956 18.6387 22 17.8779 22 17.0002H20ZM12 20.0002C9.62114 20.0002 7.51558 19.5697 6.04218 18.9148C5.30422 18.5868 4.76892 18.2222 4.43166 17.8678C4.0993 17.5186 4 17.2271 4 17.0002H2C2 17.8779 2.40438 18.6387 2.98287 19.2466C3.55645 19.8493 4.33918 20.3466 5.2299 20.7425C7.01386 21.5353 9.40829 22.0002 12 22.0002V20.0002ZM4 17.0002C4 16.6827 4.20805 16.2136 4.96356 15.6829C5.70129 15.1646 6.81544 14.7017 8.21567 14.3925L7.78433 12.4395C6.22113 12.7848 4.83528 13.3288 3.81386 14.0463C2.81023 14.7514 2 15.7472 2 17.0002H4ZM15.7843 14.3925C17.1846 14.7017 18.2987 15.1646 19.0364 15.6829C19.792 16.2136 20 16.6827 20 17.0002H22C22 15.7472 21.1898 14.7514 20.1861 14.0463C19.1647 13.3288 17.7789 12.7848 16.2157 12.4395L15.7843 14.3925ZM13 17V8.00009H11V17H13ZM14 4.99998C14 6.1046 13.1045 7.00009 12 7.00009V9.00009C14.2092 9.00009 16 7.20908 16 4.99998H14ZM12 7.00009C10.8955 7.00009 10 6.1046 10 4.99998H8C8 7.20908 9.79081 9.00009 12 9.00009V7.00009ZM10 4.99998C10 3.89542 10.8954 2.99998 12 2.99998V0.999985C9.79086 0.999985 8 2.79085 8 4.99998H10ZM12 2.99998C13.1046 2.99998 14 3.89542 14 4.99998H16C16 2.79085 14.2091 0.999985 12 0.999985V2.99998Z',
            fill: 'white',
          }),
        });
      }
      function v(e) {
        let { width: t = 20, height: a = 20, ...n } = e;
        return (0, i.jsxs)('svg', {
          width: '24',
          height: '25',
          viewBox: '0 0 24 25',
          fill: 'none',
          xmlns: 'http://www.w3.org/2000/svg',
          ...n,
          children: [
            (0, i.jsx)('path', {
              d: 'M22 21.5C22.5523 21.5 23 21.0523 23 20.5C23 19.9477 22.5523 19.5 22 19.5V21.5ZM3 4.5C3 3.94772 2.55228 3.5 2 3.5C1.44772 3.5 1 3.94772 1 4.5H3ZM4.18404 20.064L4.63803 19.173H4.63803L4.18404 20.064ZM2.43597 18.316L1.54497 18.77L2.43597 18.316ZM22 19.5H8.4V21.5H22V19.5ZM3 14.1V4.5H1V14.1H3ZM8.4 19.5C7.26339 19.5 6.47108 19.4992 5.85424 19.4488C5.24907 19.3994 4.90138 19.3072 4.63803 19.173L3.73005 20.955C4.32234 21.2568 4.96253 21.3826 5.69138 21.4422C6.40855 21.5008 7.2964 21.5 8.4 21.5V19.5ZM1 14.1C1 15.2036 0.999222 16.0914 1.05782 16.8086C1.11737 17.5375 1.24318 18.1777 1.54497 18.77L3.32698 17.862C3.19279 17.5986 3.10062 17.2509 3.05118 16.6458C3.00078 16.0289 3 15.2366 3 14.1H1ZM4.63803 19.173C4.07354 18.8854 3.6146 18.4265 3.32698 17.862L1.54497 18.77C2.02433 19.7108 2.78924 20.4757 3.73005 20.955L4.63803 19.173Z',
              fill: 'white',
            }),
            (0, i.jsx)('path', {
              d: 'M10.3534 5.85355L11.0605 5.14645H11.0605L10.3534 5.85355ZM13.6463 9.14645L12.9392 9.85355H12.9392L13.6463 9.14645ZM14.3534 9.14645L15.0605 9.85355L15.0605 9.85355L14.3534 9.14645ZM20.707 4.20711C21.0975 3.81658 21.0975 3.18342 20.707 2.79289C20.3165 2.40237 19.6833 2.40237 19.2928 2.79289L20.707 4.20711ZM5.29288 8.7929C4.90236 9.18343 4.90237 9.8166 5.2929 10.2071C5.68343 10.5976 6.3166 10.5976 6.70712 10.2071L5.29288 8.7929ZM9.64633 5.85355L8.93923 5.14645L8.93922 5.14646L9.64633 5.85355ZM15.9999 1.5C15.4476 1.5 14.9999 1.94772 14.9999 2.5C14.9999 3.05228 15.4476 3.5 15.9999 3.5V1.5ZM19.9999 7.5C19.9999 8.05228 20.4476 8.5 20.9999 8.5C21.5522 8.5 21.9999 8.05228 21.9999 7.5H19.9999ZM9.64633 6.56066L12.9392 9.85355L14.3534 8.43934L11.0605 5.14645L9.64633 6.56066ZM15.0605 9.85355L20.707 4.20711L19.2928 2.79289L13.6463 8.43934L15.0605 9.85355ZM6.70712 10.2071L10.3535 6.56065L8.93922 5.14646L5.29288 8.7929L6.70712 10.2071ZM12.9392 9.85355C13.525 10.4393 14.4748 10.4393 15.0605 9.85355L13.6463 8.43934C13.8416 8.24408 14.1582 8.24407 14.3534 8.43934L12.9392 9.85355ZM11.0605 5.14645C10.4748 4.56066 9.52501 4.56066 8.93923 5.14645L10.3534 6.56066C10.1582 6.75592 9.84159 6.75592 9.64633 6.56066L11.0605 5.14645ZM15.9999 3.5H20.4999V1.5H15.9999V3.5ZM19.9999 3V7.5H21.9999V3H19.9999ZM20.4999 3.5C20.2237 3.5 19.9999 3.27614 19.9999 3H21.9999C21.9999 2.17157 21.3283 1.5 20.4999 1.5V3.5Z',
              fill: 'white',
            }),
            (0, i.jsx)('path', {
              d: 'M6 16.5L6 14.5',
              stroke: 'white',
              strokeWidth: '2',
              strokeLinecap: 'round',
            }),
            (0, i.jsx)('path', {
              d: 'M10 16.5L10 11',
              stroke: 'white',
              strokeWidth: '2',
              strokeLinecap: 'round',
            }),
            (0, i.jsx)('path', {
              d: 'M14 16.5V13',
              stroke: 'white',
              strokeWidth: '2',
              strokeLinecap: 'round',
            }),
            (0, i.jsx)('path', {
              d: 'M18 16.5L18 10.5',
              stroke: 'white',
              strokeWidth: '2',
              strokeLinecap: 'round',
            }),
          ],
        });
      }
      function j(e) {
        let { width: t = 20, height: a = 20, ...n } = e;
        return (0, i.jsx)('svg', {
          width: t,
          height: a,
          viewBox: '0 0 236 348',
          fill: 'none',
          xmlns: 'http://www.w3.org/2000/svg',
          ...n,
          children: (0, i.jsx)('path', {
            d: 'M228.04 158.286C238.211 166.293 238.211 181.707 228.04 189.714L32.8718 343.37C19.7522 353.699 0.499983 344.353 0.499983 327.655L0.499997 20.3448C0.499998 3.6471 19.7522 -5.69857 32.8718 4.63045L228.04 158.286Z',
            fill: '#FEB80F',
          }),
        });
      }
      function N(e) {
        let { width: t = 20, height: a = 20, ...n } = e;
        return (0, i.jsx)('svg', {
          width: t,
          height: a,
          viewBox: '0 0 236 348',
          fill: 'none',
          xmlns: 'http://www.w3.org/2000/svg',
          style: { rotate: '180deg' },
          ...n,
          children: (0, i.jsx)('path', {
            d: 'M228.04 158.286C238.211 166.293 238.211 181.707 228.04 189.714L32.8718 343.37C19.7522 353.699 0.499983 344.353 0.499983 327.655L0.499997 20.3448C0.499998 3.6471 19.7522 -5.69857 32.8718 4.63045L228.04 158.286Z',
            fill: '#FEB80F',
          }),
        });
      }
      var k = a(504),
        C = a(2759);
      function E() {
        let e = (0, u.useRef)(null),
          [t, a] = (0, u.useState)(0),
          [r, d] = (0, u.useState)(!1);
        (0, u.useEffect)(() => {
          let i = () => {
              var a, i;
              window.scrollY > t
                ? null === (a = e.current) ||
                  void 0 === a ||
                  a.classList.remove('bg-opacity-[45]')
                : null === (i = e.current) ||
                  void 0 === i ||
                  i.classList.add('bg-opacity-[45]');
            },
            n = () => {
              e.current && a(e.current.clientHeight);
            };
          return (
            n(),
            window.addEventListener('scroll', i),
            window.addEventListener('resize', n),
            () => {
              window.removeEventListener('scroll', i),
                window.removeEventListener('resize', n);
            }
          );
        }, [t]);
        let c = [
            {
              id: 1,
              text: 'Dashboard',
              showSubmenu: !1,
              link: '/EMCS/Dashboard',
            },
            { id: 2, text: 'My Tasks', showSubmenu: !1, link: '/EMCS/Mytask' },
            {
              id: 3,
              text: 'Transactions',
              showSubmenu: !1,
              submenu: [
                {
                  text: 'Invoice | Packing List',
                  link: '/EMCS/CiplList',
                  icon: (0, i.jsx)(k.G, { width: 20, height: 20, icon: C.nfZ }),
                },
                {
                  text: 'RG BAST',
                  link: '/EMCS/GRList',
                  icon: (0, i.jsx)(k.G, { width: 20, height: 20, icon: C.VPG }),
                },
                {
                  text: 'Cargo List',
                  link: '/EMCS/CargoList',
                  icon: (0, i.jsx)(k.G, { width: 20, height: 20, icon: C.y3c }),
                },
              ],
            },
            {
              id: 4,
              text: 'Reports',
              showSubmenu: !1,
              submenu: [
                {
                  text: 'Detail Tracking',
                  link: '/EMCS/DetailsTracking',
                  icon: (0, i.jsx)(k.G, { width: 20, height: 20, icon: C.L5M }),
                },
                {
                  text: 'Export Activity',
                  link: '/EMCS/ExportActivity',
                  icon: (0, i.jsx)(k.G, { width: 20, height: 20, icon: C.Stf }),
                },
                {
                  text: 'Achievement',
                  link: '/EMCS/Achievement',
                  icon: (0, i.jsx)(k.G, { width: 20, height: 20, icon: C.kWN }),
                },
              ],
            },
            {
              id: 5,
              text: '',
              node: (0, i.jsx)(k.G, { icon: C.ILF }),
              nodeTooltip: __username,
              showSubmenu: !1,
              subMenuClass: 'w-[220px] -left-[100px]',
              submenu: [
                {
                  text: 'Change Password',
                  link: '/change-password',
                  icon: (0, i.jsx)(k.G, { width: 20, height: 20, icon: C.byT }),
                },
                {
                  text: 'Log out',
                  link: '/sign-out',
                  icon: (0, i.jsx)(k.G, { width: 20, height: 20, icon: C.mXR }),
                },
              ],
            },
          ],
          h = {
            hidden: { y: 20, opacity: 0 },
            visible: (e) => ({
              y: 0,
              opacity: 1,
              transition: {
                duration: 0.5,
                delay: 0.6,
                transition: { type: 'spring' },
              },
            }),
            exit: (e) => ({
              y: -20,
              opacity: 0,
              transition: { duration: 0.4, transition: { type: 'spring' } },
            }),
          },
          [p, m] = (0, u.useState)(c),
          f = (e) => {
            m((t) =>
              t.map((t, a) => {
                var i;
                return {
                  ...t,
                  showSubmenu:
                    a === e &&
                    null !== (i = t.submenu) &&
                    void 0 !== i &&
                    !!i.length &&
                    !t.showSubmenu,
                };
              })
            );
          };
        return (0, i.jsx)(i.Fragment, {
          children: (0, i.jsxs)('nav', {
            ref: e,
            className:
              'py-6 absolute w-full top-0 left-0 right-0 z-[60] bg-transparent',
            children: [
              (0, i.jsx)('div', {
                className:
                  'w-full h-full bg-black absolute -top-[100%] left-0 transition-all duration-1000 bg-opacity-[70%] \n          '.concat(
                    r ? 'translate-y-full' : 'translate-y-0',
                    ' '
                  ),
              }),
              (0, i.jsxs)(s, {
                className: 'relative flex justify-between w-[95%]',
                children: [
                  (0, i.jsx)('div', {
                    className:
                      'flex items-center text-white gap-10 cursor-pointer z-10',
                    children: (0, i.jsx)('span', {
                      className: 'w-[100px] lg:min-w-[150px]',
                      children: (0, i.jsx)(g, {
                        alt: 'trakindo emcs logo',
                        src: '/Content/EMCS/Landing-Page/logo.svg',
                        fill: !1,
                        width: 150,
                        height: 150,
                        type: 'simple',
                      }),
                    }),
                  }),
                  (0, i.jsx)('ul', {
                    className:
                      'w-full h-full absolute flex flex-1 justify-end pr-14 items-center',
                    children: p.map((e, t) => {
                      var a;
                      return (0, i.jsx)(
                        l.M,
                        {
                          children:
                            r &&
                            (0, i.jsxs)(
                              n.E.li,
                              {
                                className: 'relative select-none',
                                variants: h,
                                initial: 'hidden',
                                animate: 'visible',
                                exit: 'exit',
                                custom: t,
                                children: [
                                  (0, i.jsx)(
                                    M,
                                    { menuHandlerFn: f, index: t, item: e },
                                    'navbarkey' + t
                                  ),
                                  t < p.length - 1 &&
                                    (0, i.jsx)('span', { children: '|' }),
                                  (0, i.jsx)(l.M, {
                                    children:
                                      e.showSubmenu &&
                                      (null === (a = e.submenu) || void 0 === a
                                        ? void 0
                                        : a.length) &&
                                      (0, i.jsx)(
                                        n.E.span,
                                        {
                                          initial: { opacity: 0, y: 20 },
                                          animate: { opacity: 1, y: 0 },
                                          className:
                                            '\n                            absolute min-w-full top-[60px] bg-white bg-opacity-50 rounded-lg\n                            '.concat(
                                              e.subMenuClass
                                                ? e.subMenuClass
                                                : 'right-0 left-0',
                                              '\n                            '
                                            ),
                                          children: (0, i.jsx)('ul', {
                                            className: 'p-4 text-black',
                                            children: e.submenu.map((e, t) =>
                                              (0, i.jsx)(
                                                'li',
                                                {
                                                  children: (0, i.jsxs)(o(), {
                                                    href: e.link,
                                                    passHref: !0,
                                                    className:
                                                      'w-full rounded-lg line-clamp-1 text-left bg-transparent font-normal hover:bg-slate-800 hover:text-white flex items-center gap-2 p-2',
                                                    children: [
                                                      e.icon,
                                                      (0, i.jsx)('span', {
                                                        children: e.text,
                                                      }),
                                                    ],
                                                  }),
                                                },
                                                t
                                              )
                                            ),
                                          }),
                                        },
                                        'submenu-' + t
                                      ),
                                  }),
                                ],
                              },
                              'navbarmenuitem-' + t
                            ),
                        },
                        'menuitem-animate' + t
                      );
                    }),
                  }),
                  (0, i.jsx)('div', {
                    className: 'relative z-10',
                    children: (0, i.jsx)(x, {
                      onClick: () => d((e) => !e),
                      className:
                        '\n                  bg-transparent\n                  w-auto rounded-full \n                  transition-all duration-200\n                  '.concat(
                          r ? 'rotate-180' : 'rotate-0',
                          '\n                  '
                        ),
                      children: (0, i.jsx)(b, {
                        className: 'relative z-10',
                        color: 'white',
                        width: 20,
                        height: 20,
                      }),
                    }),
                  }),
                ],
              }),
            ],
          }),
        });
      }
      function M(e) {
        let { item: t, menuHandlerFn: a, index: n } = e;
        return t.link
          ? (0, i.jsx)(o(), {
              href: t.link,
              className:
                '\n          cursor-pointer py-2 px-4 hover:white rounded-lg\n          transition-all duration-200 mx-4 uppercase\n        hover:text-yellow-500\n          '.concat(
                  t.showSubmenu ? 'text-yellow-500 text-xl px-12' : 'text-sm',
                  '\n        '
                ),
              children: t.text,
            })
          : t.node
          ? (0, i.jsxs)('div', {
              onClick: () => a(n),
              className:
                '\n          cursor-pointer relative flex flex-col items-center group py-2\n          transition-all duration-200 mx-4 px-4\n          '.concat(
                  t.showSubmenu ? 'text-yellow-500 text-[22px]' : 'text-[16px]',
                  '\n          '
                ),
              children: [
                t.node,
                (0, i.jsx)('div', {
                  className:
                    'absolute bottom-0 flex-col items-center hidden mb-8 z-[90] w-[200px] group-hover:flex',
                  children: (0, i.jsx)('span', {
                    id: 'user-tooltip',
                    className:
                      'relative rounded-md z-10 px-2 py-1 text-xs leading-none text-black whitespace-no-wrap bg-opacity-60 bg-white shadow-lg',
                    children: t.nodeTooltip,
                  }),
                }),
              ],
            })
          : (0, i.jsx)('span', {
              onClick: () => a(n),
              className:
                '\n          cursor-pointer py-2 hover:white rounded-lg\n          transition-all duration-200 mx-4 uppercase\n        hover:text-yellow-500\n          '.concat(
                  t.showSubmenu
                    ? 'text-yellow-500 text-xl px-12'
                    : 'text-sm px-4',
                  '\n        '
                ),
              children: t.text,
            });
      }
      var L = a(8278),
        S = a(8349);
      function A(e) {
        let { scrollData: t } = e,
          [a, l] = (0, u.useState)(0),
          [r, d] = (0, u.useState)(null),
          { sectionTransformY: c } = t,
          h = [
            {
              title: 'Export',
              description:
                'Berdasarkan Undang-undang Republik Indonesia nomor 17 tahun 2006 tentang kepabeanan Pasal 1 Ayat 13, Ekspor merupakan kegiatan mengeluarkan barang dari daerah pabean. Barang Ekspor meliputi Barang Ekspor yang berada di sarana pengangkut; tempat penimbunan; atau tempat lain. Barang Ekspor adalah barang yang telah diajukan pemberitahuan pabean untuk diekspor dan telah mendapatkan nomor pendaftaran.',
              imageUrl: '/Content/EMCS/Landing-Page/images/img-slider-1.jpg',
              link: '/EMCS/ExportActivity',
            },
            {
              title: 'Incoterms 2020',
              description:
                'Incoterms atau International Commercial Terms adalah kumpulan istilah yang dibuat untuk menyamakan pengertian antara penjual dan pembeli dalam perdagangan internasional. Incoterms menjelaskan hak dan kewajiban pembeli dan penjual yang berhubungan dengan pengiriman barang. Terdiri dari 11 terminologi antara lain : EXW (Ex Work), FCA (Free Carrier), FAS (Free Alongside SHip), FOB (Free On Board), CFR (Cost & Freight), CIF (Cost Insurance & Freight), CPT (Cost Paid To), CIP (Cost Insurance Paid), DPU (Delivery at Place Unloaded), DAP (Delivery At Place), DDP (Delivery Duty Paid).',
              imageUrl: '/Content/EMCS/Landing-Page/images/img-slider-2.jpg',
              link: '/EMCS/IncotermsList',
            },
            {
              title: 'Daerah Pabean',
              description:
                'Daerah pabean adalah wilayah Republik Indonesia yang meliputi wilayah darat, perairan dan ruang udara di atasnya, serta tempat-tempat tertentu di Zona Ekonomi Eksklusif dan landas kontinen yang di dalamnya berlaku Undang-Undang ini (UNDANG-UNDANG REPUBLIK INDONESIA NOMOR 17 TAHUN 2006 TENTANG KEPABEANAN PASAL 1 AYAT 2).',
              imageUrl: '/Content/EMCS/Landing-Page/images/img-slider-3.jpg',
              link: '/EMCS/AreaList',
            },
            {
              title: 'Kawasan Pabean',
              description:
                'Kawasan pabean adalah kawasan dengan batas-batas tertentu di pelabuhan laut, bandar udara, atau tempat lain yang ditetapkan untuk lalu lintas barang yang sepenuhnya berada di bawah pengawasan Direktorat Jenderal Bea dan Cukai (UNDANG-UNDANG REPUBLIK INDONESIA NOMOR 17 TAHUN 2006 TENTANG KEPABEANAN PASAL 1 AYAT 3).',
              imageUrl: '/Content/EMCS/Landing-Page/images/img-slider-4.jpg',
              link: '/EMCS/Kppbc',
            },
            {
              title: 'Pemberitahuan Ekspor Barang',
              description:
                'Pemberitahuan Ekspor Barang yang selanjutnya disingkat dengan PEB adalah Pemberitahuan Pabean Ekspor yang digunakan untuk memberitahukan Ekspor barang umum dari dalam Daerah Pabean menuju luar Daerah Pabean (PERATURAN DIREKTUR JENDERAL BEA DAN CUKAI NOMOR PER-9/BC/2023 TENTANG TATA LAKSANA KEPABEANAN DI BIDANG EKSPOR PASAL 1 AYAT 6). PEB digunakan untuk proses kepabeanan ekspor.',
                // <b style="font-size: 18px;">Kepabeanan</b> adalah segala sesuatu yang berhubungan dengan pengawasan atas lalu lintas barang yang masuk atau keluar daerah pabean serta pemungutan bea masuk dan bea keluar (UNDANG-UNDANG REPUBLIK INDONESIA NOMOR 17 TAHUN 2006 TENTANG KEPABEANAN PASAL 1 AYAT 1).
              imageUrl: '/Content/EMCS/Landing-Page/images/img-slider-5.jpg',
              link: '/EMCS/NpePebList',
            },
          ],
          [p, m] = (0, u.useState)([...h, ...h]);
        return (
          (0, u.useEffect)(() => {
            [p.length - 2, p.length - 1].includes(a)
              ? m((e) => [...e, ...h])
              : 0 === a && (null == r || r.slideTo(5));
          }, [a]),
          (0, i.jsxs)(n.E.div, {
            style: { y: c },
            className:
              'z-20 relative w-full h-screen flex items-center overflow-hidden bg-black',
            children: [
              (0, i.jsx)(
                n.E.div,
                {
                  className:
                    'absolute left-0 top-0 h-full w-full overflow-hidden',
                  children: (0, i.jsx)(g, {
                    className: 'saturate-50',
                    src: p[a].imageUrl,
                    alt: '',
                  }),
                },
                a
              ),
              (0, i.jsx)('div', {
                className:
                  'w-full h-full absolute bg-gradient-to-tr from-black mix-blend-multiply',
              }),
              (0, i.jsxs)(s, {
                className: 'relative h-full w-[95%]',
                children: [
                  (0, i.jsxs)('div', {
                    className: 'w-[38%] relative top-[15%]',
                    children: [
                      (0, i.jsx)(
                        n.E.h1,
                        {
                          layout: !0,
                          variants: {
                            hidden: {
                              clipPath: 'inset(0% 0% 100% 0%)',
                              transition: {
                                duration: 0.5,
                                transition: { type: 'spring' },
                              },
                            },
                            visible: {
                              clipPath: 'inset(0% 0% 0% 0%)',
                              transition: {
                                duration: 0.5,
                                transition: { type: 'spring' },
                              },
                            },
                          },
                          viewport: { once: !0 },
                          initial: 'hidden',
                          whileInView: 'visible',
                          className:
                            'text-[60px] capitalize font-bold pb-4 text-gradient leading-none',
                          children: p[a].title,
                        },
                        'title-' + a
                      ),
                      (0, i.jsx)(
                        n.E.p,
                        {
                          layout: !0,
                          variants: {
                            hidden: {
                              clipPath: 'inset(0% 0% 100% 0%)',
                              transition: {
                                duration: 0.5,
                                transition: { type: 'spring' },
                              },
                            },
                            visible: {
                              clipPath: 'inset(0% 0% 0% 0%)',
                              transition: {
                                duration: 0.5,
                                delay: 0.5,
                                transition: { type: 'spring' },
                              },
                            },
                          },
                          viewport: { once: !0 },
                          initial: 'hidden',
                          whileInView: 'visible',
                          className: 'mb-12 text-base text-justify',
                          dangerouslySetInnerHTML: { __html: p[a].description },
                        },
                        'description-' + a
                      ),
                      (0, i.jsx)(
                        n.E.div,
                        {
                          layout: !0,
                          variants: {
                            hidden: {
                              y: 50,
                              opacity: 0,
                              transition: {
                                duration: 0.5,
                                transition: { type: 'spring' },
                              },
                            },
                            visible: {
                              y: 0,
                              opacity: 1,
                              transition: {
                                duration: 0.5,
                                delay: 0.5,
                                transition: { type: 'spring' },
                              },
                            },
                          },
                          viewport: { once: !0 },
                          initial: 'hidden',
                          whileInView: 'visible',
                          children: (0, i.jsx)(o(), {
                            href: p[a].link,
                            target: '_blank',
                            children: (0, i.jsx)(x, {
                              className: 'rounded-lg',
                              children: 'Explore',
                            }),
                          }),
                        },
                        'btn-' + a
                      ),
                    ],
                  }),
                  (0, i.jsxs)('div', {
                    className:
                      'w-full absolute bottom-5 left-0 z-20 flex justify-center gap-8',
                    children: [
                      (0, i.jsx)(x, {
                        onClick: () =>
                          !(null == r ? void 0 : r.animating) &&
                          (null == r ? void 0 : r.slidePrev()),
                        className:
                          'svg-white-hover bg-transparent h-[35px] w-[35px] rounded-full flex justify-center items-center',
                        children: (0, i.jsx)(N, { width: 22, height: 22 }),
                      }),
                      (0, i.jsx)(x, {
                        onClick: () =>
                          !(null == r ? void 0 : r.animating) &&
                          (null == r ? void 0 : r.slideNext()),
                        className:
                          'svg-white-hover bg-transparent h-[35px] w-[35px] rounded-full flex justify-center items-center',
                        children: (0, i.jsx)(j, { width: 22, height: 22 }),
                      }),
                    ],
                  }),
                  (0, i.jsx)('div', {
                    className:
                      'absolute left-1/2 -translate-x-1/2 right-0 bottom-[10%] w-[65%] h-[120px]',
                    children: (0, i.jsx)(L.tq, {
                      className: 'h-full w-full',
                      modules: [S.W_, S.LW],
                      slidesPerView: 5,
                      initialSlide: 5,
                      onSlideChange: (e) => l(e.realIndex),
                      onSwiper: (e) => d(e),
                      centeredSlides: !0,
                      spaceBetween: 10,
                      speed: 800,
                      slideToClickedSlide: !0,
                      breakpoints: {
                        1068: { slidesPerView: 5 },
                        768: { slidesPerView: 2 },
                        268: { slidesPerView: 1 },
                      },
                      children: p.map((e, t) =>
                        (0, i.jsx)(
                          L.o5,
                          {
                            style: { display: 'flex', alignItems: 'center' },
                            className: 'relative w-full cursor-pointer',
                            children: (t) => {
                              let { isActive: a, isNext: n, isPrev: l } = t;
                              return (0, i.jsxs)('div', {
                                className:
                                  'relative overflow-hidden rounded-lg w-full transition-all duration-300\n                        '
                                    .concat(
                                      a ? 'h-[90%]' : 'h-[70%]]',
                                      '\n                        '
                                    )
                                    .concat(
                                      l || n ? 'h-[80%]' : 'h-[70%]',
                                      '\n                        '
                                    )
                                    .concat(
                                      'h-[70%]',
                                      '\n                        '
                                    ),
                                children: [
                                  (0, i.jsxs)('div', {
                                    className:
                                      'absolute h-full w-full bg-black text-white z-20 bg-opacity-20 flex justify-end flex-col items-center pb-4 font-bold opacity-0 hover:opacity-100 transition-opacity duration-300',
                                    children: [
                                      (0, i.jsx)('p', {
                                        className:
                                          'text-sm line-clamp-1 w-[60%] text-center capitalize',
                                        children: e.title,
                                      }),
                                      (0, i.jsx)('div', {
                                        className:
                                          'w-[50%] mx-auto h-[1px] rounded-lg bg-white my-2',
                                      }),
                                    ],
                                  }),
                                  (0, i.jsx)('div', {
                                    className:
                                      'overflow-hidden rounded-lg relative w-full h-full',
                                    children: (0, i.jsx)(g, {
                                      className:
                                        'rounded-lg transition-all duration-500\n                          '.concat(
                                          a
                                            ? 'opacity-100'
                                            : 'saturate-0 blur-[1px]',
                                          '\n                          '
                                        ),
                                      src: e.imageUrl,
                                      alt: 'slide',
                                    }),
                                  }),
                                ],
                              });
                            },
                          },
                          t
                        )
                      ),
                    }),
                  }),
                ],
              }),
            ],
          })
        );
      }
      function P(e) {
        let { scrollData: t } = e;
        return (0, i.jsx)('section', {
          className: 'h-screen z-50 relative bg-black',
          children: (0, i.jsx)(A, { scrollData: t }),
        });
      }
      var T = a(1122);
      function H(e) {
        let { scrollData: t } = e,
          [a, l] = (0, u.useState)(0),
          { sectionTransformY: r } = t,
          d = [
            {
              title: 'All-in-One Screen for Management Export',
              description:
                'Integrated platform simplifies user export tasks by providing a consolidates all export-related functionalities',
              icon: (0, i.jsx)(w, {}),
              link: '/EMCS/Dashboard',
            },
            {
              title: 'Real-time Detail Tracking',
              description:
                'Designed to provide continuous, up-to-the-minute information on the current status and progress of export processes',
              icon: (0, i.jsx)(y, {}),
              link: '/EMCS/DetailsTracking',
            },
            {
              title: 'Export Activity Monitoring',
              description:
                'Refers to the systematic observation and tracking of various export-related activities',
              icon: (0, i.jsx)(v, {}),
              link: '/EMCS/ExportActivity',
            },
          ],
          c = {
            active: 'bg-yellow-500 bg-opacity-[18%]',
            inactive: 'bg-black',
          };
        return (0, i.jsx)(n.E.section, {
          style: { y: r },
          className:
            'relative bg-black h-screen z-50 py-24 w-full overflow-hidden',
          children: (0, i.jsxs)(s, {
            className: 'z-30 flex gap-12',
            children: [
              (0, i.jsxs)('div', {
                className: 'flex w-full flex-col gap-6 z-30',
                children: [
                  (0, i.jsx)('div', {
                    className: 'mb-4',
                    children: (0, i.jsx)('h1', {
                      className:
                        'text-gradient text-2xl lg:text-5xl font-semibold lg:leading-normal',
                      children: 'Integrated Dashboard Summary',
                    }),
                  }),
                  (0, i.jsx)('div', {
                    className: 'flex flex-col gap-4',
                    children: d.map((e, t) =>
                      (0, i.jsxs)(
                        o(),
                        {
                          href: e.link,
                          passHref: !0,
                          onMouseEnter: () => l(t),
                          onMouseLeave: () => l(0),
                          className:
                            'relative flex gap-4 rounded-xl items-start p-4 lg:p-6 cursor-pointer transition-all duration-200 ease-linear \n                  '.concat(
                              a === t ? c.active : c.inactive
                            ),
                          children: [
                            (0, i.jsx)('span', {
                              className: 'pt-1',
                              children: e.icon,
                            }),
                            (0, i.jsxs)('div', {
                              className:
                                'flex justify-between items-center flex-1',
                              children: [
                                (0, i.jsxs)('div', {
                                  children: [
                                    (0, i.jsx)('p', {
                                      className: 'text-lg',
                                      children: e.title,
                                    }),
                                    (0, i.jsx)('p', {
                                      className: 'text-gray-300 text-sm',
                                      children: e.description,
                                    }),
                                  ],
                                }),
                                (0, i.jsxs)('span', {
                                  className: 'h-full basis-20 text-right',
                                  children: [
                                    (0, i.jsx)(f, {
                                      className:
                                        '\n                          '.concat(
                                          t === a ? 'opacity-100' : 'opacity-0',
                                          '\n                          hidden md:block transition-opacity duration-100 ease-linear float-right\n                        '
                                        ),
                                      width: 50,
                                      height: 50,
                                    }),
                                    (0, i.jsx)(T.Z, {
                                      width: 20,
                                      height: 20,
                                      className:
                                        '\n                          '.concat(
                                          t === a ? 'opacity-100' : 'opacity-0',
                                          '\n                          block md:hidden transition-opacity duration-100 ease-linear float-right\n                        '
                                        ),
                                    }),
                                  ],
                                }),
                              ],
                            }),
                          ],
                        },
                        t
                      )
                    ),
                  }),
                ],
              }),
              (0, i.jsx)('div', {
                className: 'w-full flex justify-center items-end relative',
                children: (0, i.jsx)('div', {
                  className:
                    'w-full h-[385px] bg-dark-primary relative rounded-md flex justify-center items-center overflow-hidden',
                  children: (0, i.jsx)('div', {
                    className:
                      'relative flex justify-center items-center h-[92%] w-[95%] overflow-hidden',
                    children: (0, i.jsx)('div', {
                      style: {
                        backgroundImage:
                          "url('/Content/EMCS/Landing-Page/images/app-screenshot-".concat(
                            a + 1,
                            ".png')"
                          ),
                      },
                      className:
                        'bg-white w-full h-full bg-center bg-contain bg-no-repeat',
                    }),
                  }),
                }),
              }),
            ],
          }),
        });
      }
      a(6978), a(7644), a(501), a(9734), a(4244);
      var I = a(4570),
        D = a(9291);
      function Z() {
        let [e, t] = (0, u.useState)(null),
          [a, r] = (0, u.useState)(0),
          [o, d] = (0, u.useState)('left'),
          [h, p] = (0, u.useState)('right'),
          [m, f] = (0, u.useState)(!0),
          b = [
            {
              title: 'Our Commitment',
              bgImageUrl: (0, i.jsx)(g, {
                className: 'grayscale blur-[2px]',
                alt: 'header-1',
                src: '/Content/EMCS/Landing-Page/images/header/slide-01-bg.jpg',
                type: 'simple',
              }),
            },
            {
              title: 'Our Best Teamwork',
              bgImageUrl: (0, i.jsx)(g, {
                className: '',
                alt: 'header-2',
                src: '/Content/EMCS/Landing-Page/images/header/slide-02-bg.jpg',
                type: 'simple',
              }),
            },
            {
              title: 'Our Pride',
              bgImageUrl: (0, i.jsx)(g, {
                className: 'saturate-50 grayscale-[50%]',
                alt: 'header-3',
                src: '/Content/EMCS/Landing-Page/images/header/slide-03-bg.jpg',
                type: 'simple',
              }),
            },
            {
              title: 'Our Excellent Service',
              bgImageUrl: (0, i.jsx)(g, {
                className: 'saturate-50 grayscale-[60%] blur-[2px]',
                alt: 'header-4',
                src: '/Content/EMCS/Landing-Page/images/header/slide-04-bg.jpg',
                type: 'simple',
              }),
            },
            {
              title: 'Our Innovation',
              bgImageUrl: (0, i.jsx)(g, {
                className: 'saturate-50 grayscale-[60%] blur-[2px]',
                alt: 'header-5',
                src: '/Content/EMCS/Landing-Page/images/header/slide-05-bg.png',
                type: 'simple',
              }),
            },
          ],
          w = (e) => ({
            initial: { scale: 1 },
            animate: {
              scale: e ? 1.1 : 1,
              transition: { scale: { duration: 5, type: 'spring' } },
            },
          });
        return (0, i.jsxs)('header', {
          className:
            'z-10 h-screen relative super-wide:h-[800px] w-full flex justify-center items-center overflow-hidden',
          children: [
            (0, i.jsx)('div', {
              className:
                'w-full h-full bg-black bg-opacity-20 top-0 left-0 absolute z-[21]',
            }),
            (0, i.jsxs)('div', {
              className:
                'w-full absolute bottom-5 left-0 z-50 flex justify-center gap-8',
              children: [
                (0, i.jsx)(x, {
                  onClick: () =>
                    !(null == e ? void 0 : e.animating) &&
                    (null == e ? void 0 : e.slidePrev()),
                  className:
                    'svg-white-hover bg-transparent h-[35px] w-[35px] rounded-full flex justify-center items-center',
                  children: (0, i.jsx)(N, { width: 22, height: 22 }),
                }),
                (0, i.jsx)(x, {
                  onClick: () =>
                    !(null == e ? void 0 : e.animating) &&
                    (null == e ? void 0 : e.slideNext()),
                  className:
                    'svg-white-hover bg-transparent h-[35px] w-[35px] rounded-full flex justify-center items-center',
                  children: (0, i.jsx)(j, { width: 22, height: 22 }),
                }),
              ],
            }),
            (0, i.jsx)('div', {
              className:
                'w-full h-full absolute top-0 left-0 bg-transparent flex justify-center items-end z-40',
              children: (0, i.jsx)(s, {
                className:
                  'absolute bottom-[100px] flex flex-col w-[95%]\n          '
                    .concat(
                      'left' === o ? 'items-start' : 'items-end',
                      '\n          '
                    )
                    .concat(
                      'left' === o ? 'text-left' : 'text-right',
                      '\n          '
                    ),
                children: (0, i.jsx)(l.M, {
                  mode: 'wait',
                  children: (0, i.jsxs)(
                    n.E.div,
                    {
                      initial: { opacity: 0, x: 'left' === o ? -200 : 200 },
                      animate: {
                        opacity: 1,
                        x: 0,
                        transition: { duration: 1, delay: 1 },
                      },
                      exit: { display: 'none' },
                      transition: {
                        type: 'tween',
                        stiffness: 0,
                        duration: 0.6,
                      },
                      layout: !0,
                      children: [
                        (0, i.jsx)('div', {
                          className: 'text-[30px] md:text-5xl font-[200] mb-2',
                          children: "It's about",
                        }),
                        (0, i.jsx)('div', {
                          className: ''.concat(
                            c().className,
                            ' font-[200] overflow-hidden text-7xl mb-2'
                          ),
                          children: (0, i.jsx)('span', {
                            className:
                              'font-[300] md:text-[100px] relative block',
                            children: b[a].title,
                          }),
                        }),
                        (0, i.jsxs)('div', {
                          className: 'flex gap-2 items-center text-5xl '.concat(
                            'left' === o ? 'justify-start' : 'justify-end'
                          ),
                          children: [
                            (0, i.jsx)('span', {
                              className: 'font-[200]',
                              children: 'to',
                            }),
                            (0, i.jsx)('span', {
                              className:
                                'font-bold text-yellow-400 italic pt-2',
                              children: (0, i.jsx)(g, {
                                type: 'simple',
                                className: 'max-h-[40px]',
                                alt: '',
                                src: '/Content/EMCS/Landing-Page/images/header/advancing-you-forward.png',
                                width: 500,
                                height: 500,
                                fill: !1,
                              }),
                            }),
                          ],
                        }),
                      ],
                    },
                    'heading-' + a
                  ),
                }),
              }),
            }),
            (0, i.jsx)(l.M, {
              mode: 'wait',
              children:
                0 === a &&
                (0, i.jsx)(n.E.div, {
                  className: 'absolute z-20 h-full w-full',
                  initial: { y: -1e3 },
                  animate: {
                    y: 0,
                    transition: { duration: 4, type: 'spring' },
                  },
                  exit: {
                    x: -1e3,
                    transition: { duration: 4, type: 'spring' },
                  },
                  children: (0, i.jsx)(
                    n.E.div,
                    {
                      layout: !0,
                      initial: { scale: 1, x: 0, y: 0 },
                      animate: {
                        scale: 0.75,
                        x: 200,
                        y: 250,
                        transition: {
                          scale: { duration: 5, delay: 2, type: 'spring' },
                          x: { duration: 5, delay: 2, type: 'spring' },
                          y: { duration: 5, delay: 2, type: 'spring' },
                          transition: { type: 'spring' },
                        },
                      },
                      className: 'absolute z-20 bottom-[14%] left-[20%]',
                      children: (0, i.jsx)(g, {
                        alt: 'foreground-' + a,
                        src: '/Content/EMCS/Landing-Page/images/header/slide-01-fg.png',
                        width: 500,
                        height: 500,
                        fill: !1,
                        type: 'no-effect',
                        className: 'rotate-2 grayscale-[30%]',
                        priority: !0,
                      }),
                    },
                    'fg-parallax-01' + a
                  ),
                }),
            }),
            (0, i.jsx)(l.M, {
              mode: 'wait',
              children:
                1 === a &&
                (0, i.jsxs)(n.E.div, {
                  initial: { y: 1e3 },
                  animate: {
                    y: 0,
                    transition: { duration: 1, delay: 0.5, type: 'tween' },
                  },
                  exit: { y: 1e3, transition: { duration: 3, type: 'spring' } },
                  className: 'absolute top-0 left-0 z-[20] h-full w-full',
                  children: [
                    (0, i.jsx)(
                      n.E.div,
                      {
                        initial: { x: 100, y: 50 },
                        animate: {
                          x: 0,
                          y: 0,
                          transition: { duration: 5, delay: 1, type: 'tween' },
                        },
                        className: 'w-full h-full absolute right-0 z-20',
                        children: (0, i.jsx)('div', {
                          className:
                            'w-full h-full bg-no-repeat bg-[length:100%_100%] bg-center bg-header-fg-1',
                        }),
                      },
                      'fg-parallax-02' + a
                    ),
                    (0, i.jsx)(
                      n.E.div,
                      {
                        initial: { y: 50, x: 20 },
                        animate: {
                          y: 0,
                          x: 0,
                          transition: { duration: 5, delay: 1, type: 'tween' },
                        },
                        className: 'w-full h-full absolute z-[19]',
                        children: (0, i.jsx)('div', {
                          className:
                            'w-full h-full bg-cover bg-center bg-header-fg-2',
                        }),
                      },
                      'fg-parallax-02' + a
                    ),
                    (0, i.jsx)(
                      n.E.div,
                      {
                        initial: { y: 50 },
                        animate: {
                          y: 0,
                          transition: { duration: 5, delay: 1, type: 'tween' },
                        },
                        className: 'w-full h-full absolute z-[17]',
                        children: (0, i.jsx)('div', {
                          className:
                            'w-full h-full bg-cover bg-center bg-header-fg-3',
                        }),
                      },
                      'fg-parallax-02' + a
                    ),
                    (0, i.jsx)(
                      n.E.div,
                      {
                        className: 'w-full h-full absolute z-[18]',
                        initial: { x: -50, y: 50 },
                        animate: {
                          x: 0,
                          y: 0,
                          transition: { duration: 5, delay: 1, type: 'tween' },
                        },
                        children: (0, i.jsx)('div', {
                          className:
                            'w-full h-full bg-cover bg-center bg-header-fg-4',
                        }),
                      },
                      'fg-parallax-02' + a
                    ),
                  ],
                }),
            }),
            (0, i.jsx)(l.M, {
              mode: 'wait',
              initial: !1,
              custom: h,
              children:
                2 === a &&
                (0, i.jsxs)(n.E.div, {
                  variants: {
                    initial: (e) => ({ y: 1e3 }),
                    animate: (e) => ({
                      y: 0,
                      transition: { duration: 1, delay: 0.5, type: 'tween' },
                    }),
                    exit: (e) => ({
                      x: 'right' === e ? -2e3 : 1e3,
                      transition: { duration: 3, type: 'spring' },
                    }),
                  },
                  initial: 'initial',
                  animate: 'animate',
                  exit: 'exit',
                  custom: h,
                  className: 'absolute top-0 left-0 z-[20] h-full w-full',
                  children: [
                    (0, i.jsx)(
                      n.E.div,
                      {
                        initial: { x: 100, y: 50 },
                        animate: {
                          x: 0,
                          y: 0,
                          transition: {
                            x: { duration: 5 },
                            y: { duration: 5 },
                            scale: { duration: 5 },
                            type: 'spring',
                          },
                        },
                        className: 'absolute -bottom-20 right-0 z-[20]',
                        children: (0, i.jsx)(g, {
                          alt: 'foreground-' + a,
                          src: '/Content/EMCS/Landing-Page/images/header/slide-03-fg-02.png',
                          type: 'no-effect',
                          fill: !1,
                          width: 550,
                          height: 550,
                          priority: !0,
                        }),
                      },
                      'fg-parallax-03' + a
                    ),
                    (0, i.jsx)(
                      n.E.div,
                      {
                        initial: { x: 50, y: 20 },
                        animate: {
                          y: 0,
                          x: 0,
                          transition: {
                            x: { duration: 5 },
                            y: { duration: 5 },
                            scale: { duration: 5 },
                            type: 'spring',
                          },
                        },
                        className: 'absolute -bottom-20 right-[300px] z-[19]',
                        children: (0, i.jsx)(g, {
                          alt: 'foreground-' + a,
                          src: '/Content/EMCS/Landing-Page/images/header/slide-03-fg-01.png',
                          type: 'no-effect',
                          fill: !1,
                          width: 480,
                          height: 480,
                          priority: !0,
                        }),
                      },
                      'fg-parallax-03' + a
                    ),
                  ],
                }),
            }),
            (0, i.jsx)(l.M, {
              mode: 'wait',
              initial: !1,
              custom: h,
              children:
                [3, 4].includes(a) &&
                (0, i.jsx)(n.E.div, {
                  className:
                    '\n            absolute bottom-0 z-20 transition-all duration-1000 ease-in-out\n            '
                      .concat(3 === a ? 'right-4' : '', '\n            ')
                      .concat(4 === a ? 'right-[42%]' : '', '\n            '),
                  children: (0, i.jsx)(n.E.div, {
                    variants: {
                      initial: { y: 1e3, scale: 1.1 },
                      animate: {
                        y: 0,
                        scale: 1,
                        transition: {
                          y: { duration: 1, type: 'tween' },
                          scale: { duration: 12, delay: 1, type: 'spring' },
                        },
                      },
                      exit: (e) => ({
                        x: 'right' === e ? -2e3 : 1e3,
                        transition: { duration: 3, type: 'spring' },
                      }),
                    },
                    initial: 'initial',
                    animate: 'animate',
                    exit: 'exit',
                    className: 'w-full h-full',
                    children: (0, i.jsx)(g, {
                      alt: 'foreground-' + a,
                      src: '/Content/EMCS/Landing-Page/images/header/slide-02-fg.png',
                      type: 'no-effect',
                      fill: !1,
                      width: 800,
                      height: 800,
                      priority: !0,
                    }),
                  }),
                }),
            }),
            (0, i.jsx)(L.tq, {
              modules: [S.pt, S.xW],
              effect: '',
              className: 'h-full w-full',
              slidesPerView: 1,
              initialSlide: 0,
              onSwiper: (e) => t(e),
              onTransitionStart: () => f(!1),
              onTransitionEnd: () => f(!0),
              onSlideChange: (e) => {
                e.activeIndex > e.previousIndex ? p('right') : p('left'),
                  r(e.activeIndex),
                  4 === e.activeIndex ? d('right') : d('left');
              },
              speed: 1500,
              rewind: !1,
              children: b.map((e, t) =>
                (0, i.jsx)(
                  L.o5,
                  {
                    className: 'relative h-full w-full overflow-hidden',
                    children: (0, i.jsxs)('div', {
                      className: 'relative h-full w-full overflow-hidden',
                      children: [
                        (0, i.jsx)('div', {
                          className:
                            'w-full h-full absolute top-0 left-0 z-10 bg-black bg-opacity-25',
                        }),
                        (0, i.jsx)(l.M, {
                          mode: 'wait',
                          children: (0, i.jsx)(
                            n.E.div,
                            {
                              layout: !0,
                              variants: w(t === a && m),
                              initial: 'initial',
                              animate: 'animate',
                              exit: 'exit',
                              className: 'h-full w-full absolute',
                              children: e.bgImageUrl,
                            },
                            'bg-parallax' + t
                          ),
                        }),
                      ],
                    }),
                  },
                  t
                )
              ),
            }),
          ],
        });
      }
      function z() {
        let e = (0, u.useRef)(null),
          { scrollYProgress: t } = (0, I.v)({
            target: e,
            offset: ['start start', 'end start'],
          }),
          a = (0, D.H)(t, [0, 1], ['0%', '-100%']),
          n = (0, D.H)(t, [0, 1], ['0%', '10%']),
          l = (0, D.H)(t, [0, 1], ['35%', '-200%']),
          s = (0, D.H)(t, [0, 1], ['180%', '-32%']),
          r = (0, D.H)(t, [0, 1], ['-30%', '5%']),
          o = (0, D.H)(t, [0, 1], ['30%', '-5%']);
        return (0, i.jsxs)('main', {
          ref: e,
          className: 'bg-black text-white',
          children: [
            (0, i.jsx)(E, {}),
            (0, i.jsx)(Z, {}),
            (0, i.jsx)(P, {
              scrollData: { sectionTransformY: a, imageTransformY: n },
            }),
            (0, i.jsx)(H, { scrollData: { sectionTransformY: l } }),
            (0, i.jsx)(h, {
              scrollData: {
                sectionTransformY: s,
                objLeftTransformX: r,
                objRightTransformX: o,
              },
            }),
          ],
        });
      }
    },
  },
  function (e) {
    e.O(0, [676, 39, 174, 971, 938, 744], function () {
      return e((e.s = 456));
    }),
      (_N_E = e.O());
  },
]);
