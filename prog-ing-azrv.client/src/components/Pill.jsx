export default function Pill({ variant = 'yellow', children }) {
    return <span className={`ads-pill ads-pill-${variant}`}>{children}</span>;
}
