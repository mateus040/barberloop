import React, { useEffect, useId, useRef, useState } from "react";
import { Check, ChevronDown } from "lucide-react";

// The native select keeps form submission semantics while the visible control
// provides a consistent, keyboard-operable listbox across the application.
export default function Select({ children, value, defaultValue, onChange, name, disabled, "aria-label": ariaLabel }) {
  const options = React.Children.toArray(children).filter(React.isValidElement).map((option) => ({
    value: String(option.props.value ?? option.props.children),
    label: option.props.children,
    disabled: !!option.props.disabled,
  }));
  const [internal, setInternal] = useState(() => String(defaultValue ?? options[0]?.value ?? ""));
  const selected = String(value ?? internal);
  const selectedIndex = Math.max(0, options.findIndex((option) => option.value === selected));
  const [open, setOpen] = useState(false);
  const [active, setActive] = useState(selectedIndex);
  const [upward, setUpward] = useState(false);
  const root = useRef(null);
  const trigger = useRef(null);
  const search = useRef({ text: "", at: 0 });
  const listId = useId();

  useEffect(() => {
    if (!open) return;
    const outside = (event) => { if (!root.current?.contains(event.target)) setOpen(false); };
    const resize = () => setOpen(false);
    document.addEventListener("pointerdown", outside);
    window.addEventListener("resize", resize);
    return () => { document.removeEventListener("pointerdown", outside); window.removeEventListener("resize", resize); };
  }, [open]);
  useEffect(() => {
    if (open) document.getElementById(`${listId}-option-${active}`)?.scrollIntoView({ block: "nearest" });
  }, [active, listId, open]);

  function show(index = selectedIndex) {
    const box = trigger.current?.getBoundingClientRect();
    const dialog = trigger.current?.closest("dialog")?.getBoundingClientRect();
    const lowerEdge = Math.min(window.innerHeight, dialog?.bottom ?? window.innerHeight);
    const upperEdge = Math.max(0, dialog?.top ?? 0);
    const desiredHeight = Math.min(options.length * 46 + 12, 246);
    setUpward(box && lowerEdge - box.bottom < desiredHeight && box.top - upperEdge > lowerEdge - box.bottom);
    setActive(index);
    setOpen(true);
  }
  function choose(index) {
    const option = options[index];
    if (!option || option.disabled) return;
    if (value === undefined) setInternal(option.value);
    onChange?.({ target: { value: option.value }, currentTarget: { value: option.value } });
    setOpen(false);
    trigger.current?.focus();
  }
  function nextEnabled(index, direction) {
    for (let i = 1; i <= options.length; i++) {
      const candidate = (index + direction * i + options.length) % options.length;
      if (!options[candidate].disabled) return candidate;
    }
    return index;
  }
  function handleKey(event) {
    if (["ArrowDown", "ArrowUp", "Home", "End"].includes(event.key)) {
      event.preventDefault();
      const current = open ? active : selectedIndex;
      let next = event.key === "Home" ? options.findIndex((item) => !item.disabled) : event.key === "End" ? options.findLastIndex((item) => !item.disabled) : nextEnabled(current, event.key === "ArrowDown" ? 1 : -1);
      if (next < 0) return;
      if (open) setActive(next); else show(next);
    } else if (event.key === "Enter" || event.key === " ") {
      event.preventDefault();
      if (open) choose(active); else show();
    } else if (event.key === "Escape" && open) {
      event.preventDefault(); event.stopPropagation(); setOpen(false);
    } else if (event.key === "Tab") {
      setOpen(false);
    } else if (event.key.length === 1 && !event.ctrlKey && !event.metaKey && !event.altKey) {
      const now = Date.now();
      const text = (now - search.current.at > 700 ? "" : search.current.text) + event.key.toLocaleLowerCase("pt-BR");
      search.current = { text, at: now };
      const index = options.findIndex((item) => !item.disabled && String(item.label).toLocaleLowerCase("pt-BR").startsWith(text));
      if (index >= 0) { event.preventDefault(); if (open) setActive(index); else show(index); }
    }
  }
  return <span className={"field-select" + (open ? " is-open" : "") + (upward ? " opens-up" : "")} ref={root}>
    <button ref={trigger} type="button" role="combobox" aria-label={ariaLabel} aria-expanded={open} aria-controls={listId} aria-haspopup="listbox" aria-activedescendant={open ? `${listId}-option-${active}` : undefined} disabled={disabled} className="field-select-trigger" onClick={(event) => { event.preventDefault(); open ? setOpen(false) : show(); }} onKeyDown={handleKey}>
      <span className="field-select-value">{options[selectedIndex]?.label}</span><ChevronDown className="field-select-chevron" size={18} aria-hidden="true"/>
    </button>
    <select className="field-select-native" name={name} value={selected} disabled={disabled} onChange={() => {}} tabIndex={-1} aria-hidden="true">{children}</select>
    {open && <span id={listId} role="listbox" className="field-select-menu">{options.map((option, index) => <span key={option.value} id={`${listId}-option-${index}`} role="option" aria-selected={option.value === selected} aria-disabled={option.disabled || undefined} className={"field-select-option" + (index === active ? " is-active" : "") + (option.value === selected ? " is-selected" : "")} onPointerMove={() => !option.disabled && setActive(index)} onPointerDown={(event) => event.preventDefault()} onClick={(event) => { event.preventDefault(); event.stopPropagation(); choose(index); }}><span>{option.label}</span>{option.value === selected && <Check size={17} aria-hidden="true"/>}</span>)}</span>}
  </span>;
}
